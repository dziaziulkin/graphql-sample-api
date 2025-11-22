# GraphQL Sample API

This repository contains a HotChocolate GraphQL gateway (`Sample.Api.GraphQL`) that fans out to two sample REST services (`Sample.Services.Users` and `Sample.Services.Orders`) through Dapr service invocation. Use the solution to experiment with orchestrating multiple backends behind a GraphQL boundary.

## Prerequisites

- [.NET SDK 10.0+](https://dotnet.microsoft.com/download).
- [Dapr CLI 1.14+](https://docs.dapr.io/getting-started/install-dapr/) with Docker running.
- (First time only) Run `dapr init --slim` to spin up the Dapr sidecars and placement service locally.

## Restore & Build

```bash
dotnet restore graphql-sample-api.slnx
dotnet build graphql-sample-api.slnx
```

You can also open `graphql-sample-api.slnx` in your IDE of choice and build from there.

## Run the Solution with Dapr

The root `dapr.yaml` is a [multi-app configuration](https://docs.dapr.io/operations/hosting/multi-app-overview/) that launches the GraphQL gateway and both backing services with a single command.

```bash
# from the repository root
dapr run -f ./
```

This starts the following apps, each with its own Dapr sidecar:

- `graphql-api` (port `8080`) – GraphQL endpoint.
- `orders-service` (port `8081`) – sample Orders REST API.
- `users-service` (port `8082`) – sample Users REST API.

Leave the processes running while you interact with the solution. To stop everything, press `Ctrl+C` in the terminal or run `dapr stop -f ./`.

## Smoke Test the GraphQL Endpoint

Once the apps are up:

1. Open `http://localhost:8080/graphql` in a browser/GraphQL client.
2. Execute a simple query such as:

   ```graphql
   query Users {
     users {
       id
       email
       firstName
       lastName
     }
   }
   ```

## Sample GraphQL Queries

The seed data provisions three users with 10 orders and 5 return requests per user so you can explore pagination, filtering, sorting, and extended types immediately.

### Paginated users with nested orders

```graphql
query ActiveUsersWithOrders {
  users(
    skip: 0
    take: 2
    where: { isActive: { eq: true } }
    order: { createdAt: DESC }
  ) {
    totalCount
    items {
      id
      email
      firstName
      lastName
      orders(take: 3, order: { createdAt: DESC }) {
        totalCount
        items {
          id
          status
          total
          createdAt
        }
      }
    }
  }
}
```

### Filtered and sorted orders for a specific user

```graphql
query CompletedOrders {
  orders(
    userId: "9b2bd8d1-3050-4c0e-b55a-2e88be18284d"
    input: { status: COMPLETED }
    where: { total: { gt: 100 } }
    order: { createdAt: DESC }
    take: 5
  ) {
    totalCount
    items {
      id
      status
      total
      createdAt
      items {
        productName
        quantity
        unitPrice
      }
    }
  }
}
```

### Order-level returns

```graphql
query OrdersWithReturns {
  orders(userId: "9b2bd8d1-3050-4c0e-b55a-2e88be18284d", take: 5) {
    items {
      id
      status
      returns {
        id
        status
        reason
      }
      user {
        id
        email
        firstName
        lastName
      }
    }
  }
}
```
