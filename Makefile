.PHONY: build test frontend-build dev-api dev-web docker-up docker-up-tls tls-cert docker-down

build:
	dotnet build RWD.NumPicker.slnx

test:
	dotnet test RWD.NumPicker.slnx

frontend-build:
	cd src/Frontend && npm ci && npm run typecheck && npm run build

dev-api:
	dotnet run --project src/Backend/RWD.NumPicker.Api/RWD.NumPicker.Api.csproj

dev-web:
	cd src/Frontend && npm run dev

docker-up:
	@test -f .env || cp .env.example .env
	docker compose up --build -d
	@echo "App is running at http://localhost:8083"

tls-cert:
	mkdir -p certs
	@if command -v mkcert >/dev/null 2>&1; then \
		mkcert -cert-file certs/cert.pem -key-file certs/key.pem localhost 127.0.0.1; \
		echo "Generated locally trusted cert via mkcert (run 'mkcert -install' once if not yet trusted)."; \
	else \
		openssl req -x509 -newkey rsa:4096 -nodes -sha256 -days 365 \
			-keyout certs/key.pem -out certs/cert.pem \
			-subj "/CN=localhost" \
			-addext "subjectAltName=DNS:localhost,IP:127.0.0.1"; \
		echo "Generated self-signed cert via openssl (install 'mkcert' for browser-trusted local certs)."; \
	fi

docker-up-tls:
	@test -f .env || cp .env.example .env
	docker compose -f docker-compose.yml -f docker-compose.tls.yml up --build -d
	@echo "App is running at https://localhost:8084"

docker-down:
	docker compose down
