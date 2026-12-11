package main

import (
	"context"
	"errors"
	"log/slog"
	"net/http"
	"os"
	"os/signal"
	"syscall"
	"time"

	"go-health-api/internal/handlers"

	"github.com/prometheus/client_golang/prometheus/promhttp"
)

const addr = ":8080"

// newRouter wires all routes. Kept separate from main so tests can use it.
func newRouter() http.Handler {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /health", handlers.Health)
	mux.Handle("GET /metrics", promhttp.Handler())
	return mux
}

func main() {
	// Lets a distroless container run its own HEALTHCHECK (no curl inside).
	if len(os.Args) > 1 && os.Args[1] == "healthcheck" {
		resp, err := http.Get("http://localhost:8080/health")
		if err != nil || resp.StatusCode != http.StatusOK {
			os.Exit(1)
		}
		os.Exit(0)
	}

	srv := &http.Server{Addr: addr, Handler: newRouter(), ReadHeaderTimeout: 5 * time.Second}

	go func() {
		slog.Info("listening", "addr", srv.Addr, "version", handlers.Version)
		if err := srv.ListenAndServe(); err != nil && !errors.Is(err, http.ErrServerClosed) {
			slog.Error("server error", "err", err)
			os.Exit(1)
		}
	}()

	stop := make(chan os.Signal, 1)
	signal.Notify(stop, syscall.SIGINT, syscall.SIGTERM)
	<-stop

	ctx, cancel := context.WithTimeout(context.Background(), 15*time.Second)
	defer cancel()
	_ = srv.Shutdown(ctx) // drain in-flight requests
	slog.Info("shutdown complete")
}
