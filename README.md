# ChatDemo Showcase

[![GitHub tag](https://img.shields.io/github/v/tag/P4NTER/ChatDemo-Showcase?style=flat)](https://github.com/P4NTER/ChatDemo-Showcase/tags)
[![Tests](https://github.com/P4NTER/ChatDemo-Showcase/actions/workflows/tests.yml/badge.svg)](https://github.com/P4NTER/ChatDemo-Showcase/actions/workflows/tests.yml)
![.NET](https://img.shields.io/badge/.NET-5C2D91?style=flat&logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-316192?style=flat&logo=postgresql&logoColor=white)
![Redis](https://img.shields.io/badge/redis-%23DD0031.svg?style=flat&logo=redis&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=flat&logo=docker&logoColor=white)

## Description

ChatDemo is a full-stack, real-time messaging app designed in accordance with industry standards.
While currently scoped to a single global chat room, the architecture is designed for scale. I am building this project to deepen my understanding of distributed systems, moving from a standard monolith to a microservices architecture. This app is in active development and will be entirely self-hosted on a Raspberry Pi once finished.

Key Technical Highlights:

- Microservices Architecture: Services communicate internally via gRPC to minimize performance overhead.
- Real-Time Gateway: Dedicated WebSocket gateway for live messaging, typing indicators, and online status.
- High-Performance Routing: Nginx reverse proxy routing HTTP/3 traffic.
- Session Management: Redis for session-based authentication.
- Message Broker: Redis Pub/Sub as a message broker

### Quick start

Prerequisites:

- Docker Desktop - to run the app and automated tests

How to run:

- Run `start-env.bat` in the main directory (or `scripts/start-env.ps1` directly)

How to use:

- Go to [https://localhost/scalar](https://localhost/scalar) \
  or
- Open `api/api.slnx` in Visual Studio and use `auth.http` in `Manual tests` solution folder \
  or
- Import [`api/ChatDemo.postman_collection.json`](api/ChatDemo.postman_collection.json) in Postman

### Architecture

I chose to use microservices, even though it's overkill for self-hosting on Raspberry Pi, for learning purposes. To negate the performance hit I'm using gRPC for internal communication.

![architecture](images/architecture.png)

- Nginx as a reverse proxy to route traffic to my own gateways while utilizing its capabilities like HTTP/3 support
- HTTP gateway for standard HTTP traffic
- WebSocket gateway for real-time features like messaging, typing indication, status
- Redis used as a session storage for session-based authentication
- Redis Pub/Sub as a message broker for communication between microservices

### Database

![database](images/database.png)

- Separated sensitive user data for security
- Support for guest profiles

## Changelog v0.1.1

- Added unit and integration tests
- Added Auth Service repository interface
- Moved password verification logic from Repository to Service
