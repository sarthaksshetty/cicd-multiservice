package handlers

import (
	"encoding/json"
	"net/http"
)

// Version is injected at build time via -ldflags.
var Version = "dev"

func Health(w http.ResponseWriter, _ *http.Request) {
	w.Header().Set("Content-Type", "application/json")
	_ = json.NewEncoder(w).Encode(map[string]string{"status": "ok", "version": Version})
}
