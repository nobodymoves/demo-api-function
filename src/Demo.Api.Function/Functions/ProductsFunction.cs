using System.Net;
using System.Net.Http.Json;
using Demo.Api.Sdk;
using Demo.Api.Sdk.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;

namespace Demo.Api.Function.Functions;

public sealed class ProductsFunction(DemoApiClient apiClient)
{
    [Function("GetProduct")]
    public async Task<HttpResponseData> GetProduct(
        [HttpTrigger(AuthorizationLevel.Function, "get",
            Route = "products/{id}")] HttpRequestData request,
        string id)
    {
        var product = await apiClient.GetProductAsync(id);

        var response = request.CreateResponse(
            product is null ? HttpStatusCode.NotFound : HttpStatusCode.OK);

        if (product is not null)
            await response.WriteAsJsonAsync(product);

        return response;
    }

    [Function("CreateOrder")]
    public async Task<HttpResponseData> CreateOrder(
        [HttpTrigger(AuthorizationLevel.Function, "post",
            Route = "orders")] HttpRequestData request)
    {
        var orderRequest =
            await request.ReadFromJsonAsync<CreateOrderRequest>();

        if (orderRequest is null)
            return request.CreateResponse(HttpStatusCode.BadRequest);

        var order = await apiClient.CreateOrderAsync(orderRequest);

        var response = request.CreateResponse(HttpStatusCode.Created);
        await response.WriteAsJsonAsync(order);

        return response;
    }
}