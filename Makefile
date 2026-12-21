.PHONY: build test frontend-build dev-api dev-web docker-up docker-down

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
	docker compose up --build -d

docker-down:
	docker compose down
