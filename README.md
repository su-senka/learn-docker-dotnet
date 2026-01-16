# Docker + .NET Learning Kit

This repository contains a hands-on learning kit for Docker and .NET, including:

- A sample ASP.NET Core web app (minimal API) with Docker support.
- A step-by-step Jupyter Notebook (`Docker_NET_Learning.ipynb`) that teaches the basics of Docker and how to containerize the .NET app.
- Docker artifacts: a multi-stage `Dockerfile`, a `docker-compose.yml` for a reverse proxy example, and an Nginx configuration file.

## Project Overview

### Sample App

The .NET app is a minimal web API with two endpoints:

- `GET /`  
  Returns **"Hello from Docker + .NET!"** plus the value of the environment variable `APP_MESSAGE` (or a default note if not set).

- `GET /health`  
  Returns **"Healthy"** (used for basic container health-check demos).

The application is intentionally simple, focusing on containerization concepts rather than business logic.

### Docker Setup

- **Dockerfile**  
  A multi-stage Dockerfile builds the .NET 10 (LTS) app using the SDK image, then packages the published output into a slim ASP.NET runtime image.  
  The final image:
  - Runs as a non-root user
  - Listens on port `8080` (the default for ASP.NET Core in .NET 8+)

- **.dockerignore**  
  Excludes build outputs and other unnecessary files from the Docker build context to improve performance and security.

- **Docker Compose**  
  The `docker-compose.yml` defines two services:
  - `web` – the ASP.NET app container (built from the Dockerfile)
  - `proxy` – an Nginx container acting as a reverse proxy, forwarding requests on port `8080` to the web service

- **Nginx Configuration**  
  Located at `infra/nginx.conf`. This file is mounted into the Nginx container to configure proxying to the ASP.NET app.  
  It is intentionally minimal and intended for learning and demos, not production use.

## Getting Started

### Prerequisites

- Docker installed:
  - Docker Desktop (Windows / macOS), or
  - Docker Engine (Linux)

No .NET SDK is required to *run* the containers, since the runtime is included in the images.  
If you want to run or modify the app locally, the .NET 10 SDK is recommended.

### 1. Clone the Repository

Clone the repository (or download the files), then open a terminal in the repository directory.

### 2. Run the Jupyter Notebook (Optional)

The notebook `Docker_NET_Learning.ipynb` provides a guided, step-by-step tutorial with explanations and commands.  
You can open it using Jupyter Lab, Jupyter Notebook, or VS Code.

### 3. Quickstart with Docker Compose

To build and run everything together:

1. Ensure port `8080` is free on your host.
2. Run:

```bash
docker compose up -d
```

This will:
- Build the .NET app image
- Start both the `web` and `proxy` containers

Then:

- Open <http://localhost:8080> to see the greeting from the app  
  (`APP_MESSAGE` is set to **"Hello from Compose"** in the compose file).
- Visit <http://localhost:8080/health> to hit the health endpoint.

To stop and remove the containers:

```bash
docker compose down
```

### 4. Build and Run Manually

If you prefer not to use Docker Compose:

- **Build the image**:

```bash
docker build -t mywebappimage .
```

- **Run the app container**:

```bash
docker run -d -p 8080:8080 --name myapp   -e APP_MESSAGE="Hi from manual run"   mywebappimage
```

- **(Optional) Run Nginx separately**:

```bash
docker run -d -p 8080:80 --name mynginx   -v "$(pwd)/infra/nginx.conf:/etc/nginx/conf.d/default.conf:ro"   --network="host"   nginx:alpine
```

> On Linux, `--network="host"` allows Nginx to reach the app on `localhost:8080`.  
> On Docker Desktop (Windows/macOS), networking behaves differently; using Docker Compose is recommended.

- **Clean up**:

```bash
docker rm -f myapp mynginx
```

## Notes

- **Base Image Choices**  
  This project uses the default Microsoft .NET 10 images (Debian-based). These provide good compatibility and useful debugging tools.  
  Alpine-based images are smaller but use the `musl` C library, which may require additional configuration for full globalization support.  
  For learning and general compatibility, Debian-based images are recommended.

- **Multi-Stage Build Benefits**  
  The multi-stage Dockerfile keeps the final image small by excluding the SDK and build artifacts.  
  Only the compiled app and ASP.NET runtime are shipped, reducing image size and attack surface.  
  Docker layer caching also makes rebuilds faster when code has not changed.

- **Non-Root User**  
  The container runs as a non-root user (`app`), which is a security best practice.  
  Since the app listens on port `8080` (not `80`), this works without requiring elevated privileges.

- **Reverse Proxy Setup**  
  The Docker Compose setup is inspired by official Docker examples using Nginx as a reverse proxy.  
  In real-world deployments, this pattern is often used for TLS termination or routing multiple services.  
  Here, it is included primarily for educational purposes.

## References

- Docker Official Documentation – *What is a Container?*
- Docker Official Docs – *Dockerfile Best Practices*
- Microsoft Learn – *Introduction to .NET and Docker*
- Docker Samples – *Docker Compose with Nginx Proxy*
- Microsoft Docs – *.NET Docker Images*
