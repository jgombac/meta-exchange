# MetaExchange
This project contains basic implementation of matching bids and asks in a meta exchange.

## Setup
To set up the project, follow these steps:
1. Run locally:
   ```bash
   dotnet run --project src/JG.MetaExchange.Api/JG.MetaExchange.Api.csproj
   ```
2. Run in Docker:
   ```bash
   docker build -t meta-exchange .
   docker run -p 8080:8080 meta-exchange
   ```
3. Run unit tests:
   ```bash
   dotnet test
   ``` 
4. Run Console app (Static matcher for order booksdefined in code):
   ```bash
   dotnet run --project src/JG.MetaExchange.Core/JG.MetaExchange.Core.csproj <num-order-books>
   ``` 

## Basic Usage
To use the meta exchange, you can use Swagger UI available at `http://localhost:8080/swagger` after running the project.

#### /MatchOrder
Payload accepts an object
```
{
  type: int (1=Buy, 2=Sell)
  kind: int (1=Limit, 2=Market)
  price: double (only required with limit order)
  amount: double
}
```

Response will return a list of pairs of orders which are to be executed.
```
{
  trades[]: [{
    bid: Order (full entity)
	ask: Order (full entity)
	amount: double -> Full or partial amount
	price: double -> Negotiated price (Ask price if buying, Bid price if selling)
  }, ...]
  totalAmount: double
  totalPrice: double
}
```



