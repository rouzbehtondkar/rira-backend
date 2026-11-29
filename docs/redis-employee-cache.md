# Redis employee cache (learning feature)

This feature caches the gRPC `GetEmployee` response by employee ID.

## Request flow

1. `GetEmployee` asks `IEmployeeCache` for `employee:{guid}`.
2. Cache hit: return the cached Protobuf response without querying SQL Server.
3. Cache miss or Redis failure: query SQL Server, then try to populate Redis.
4. Successful employee update or delete: remove that employee's cache key.
5. Redis read/write/invalidation errors are logged; the gRPC request continues using SQL Server when possible.

The cache uses a five-minute absolute expiration. It stores the response fields returned by the existing gRPC contract, serialized as JSON. Do not put Redis on a public network; the included compose file binds its port to localhost only.

## Start Redis locally

From the repository root, with Docker Desktop running:

```bash
docker compose -f docker-compose.redis.yml up -d
docker compose -f docker-compose.redis.yml ps
```

Stop it when finished:

```bash
docker compose -f docker-compose.redis.yml down
```

The server defaults to `localhost:6379`. To configure it explicitly with User Secrets:

```bash
dotnet user-secrets set "ConnectionStrings:Redis" "localhost:6379" --project src/ViraTask.Server
```

## Observe cache behavior

- First `GetEmployee` call: cache miss, SQL Server read, then Redis write.
- Second call for the same ID: cache hit.
- Update or delete that employee: the corresponding cache key is removed.
- Stop Redis while the server is running: reads fall back to SQL Server; cache write/removal failures are logged.

The automated `EmployeeCacheTests` use a fake cache to test hit, miss/population, and invalidation behavior without requiring a Redis server.
