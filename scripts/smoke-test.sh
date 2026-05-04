#!/usr/bin/env bash
set -euo pipefail

# Feltételezi, hogy a docker compose stack fut, és a portok: 5001 (movie), 5002 (review), 5003 (mcp).
MOVIE_URL="${MOVIE_URL:-http://localhost:5001}"
REVIEW_URL="${REVIEW_URL:-http://localhost:5002}"
MCP_URL="${MCP_URL:-http://localhost:5003}"

echo "== Create movie =="
CREATE_JSON="$(curl -sS -X POST "$MOVIE_URL/movies" \
  -H 'Content-Type: application/json' \
  -d '{"title":"Smoke Test Film","year":2024,"genre":"Test","director":"CI","description":"Smoke test","posterUrl":null}')"
echo "$CREATE_JSON"
MOVIE_ID="$(node -e "console.log(JSON.parse(process.argv[1]).id)" "$CREATE_JSON")"

echo "== List movies (pagination) =="
curl -sS "$MOVIE_URL/movies?page=1&pageSize=5&q=Smoke" | head -c 500
echo

echo "== Add review =="
curl -sS -X POST "$REVIEW_URL/reviews" \
  -H 'Content-Type: application/json' \
  -d "{\"movieId\":\"$MOVIE_ID\",\"rating\":5,\"author\":\"smoke\",\"comment\":\"ok\"}"
echo

echo "== List reviews =="
curl -sS "$REVIEW_URL/reviews?movieId=$MOVIE_ID"
echo

echo "== MCP server health (browser: open $MCP_URL — use /mcp only from MCP client) =="
curl -sS -o /dev/null -w "HTTP %{http_code}\n" "$MCP_URL/health" || true

echo "Smoke API steps done. Movie id: $MOVIE_ID"
echo "MCP: használd a Cursor MCP klienst vagy egy MCP SDK-t a search_movies tool hívásához (lásd docs/user-guide.md)."
