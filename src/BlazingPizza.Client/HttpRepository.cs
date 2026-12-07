using System.Net.Http;
using System.Net.Http.Json;

public class HttpRepository : IRepository
{

	private readonly HttpClient _httpClient;

	public HttpRepository(HttpClient httpClient)
	{
		_httpClient = httpClient;
	}

	public async Task<List<OrderWithStatus>> GetOrdersAsync()
	{
		return await _httpClient.GetFromJsonAsync<List<OrderWithStatus>>("orders") ?? new();
	}

	public async Task<OrderWithStatus> GetOrderWithStatus(int orderId)
	{
		var order = await _httpClient.GetFromJsonAsync<OrderWithStatus>($"orders/{orderId}");
		if (order is null) throw new ArgumentNullException(nameof(order));
		return order;
	}

	public async Task<List<PizzaSpecial>> GetSpecials()
	{
		return await _httpClient.GetFromJsonAsync<List<PizzaSpecial>>("specials") ?? new();
	}

	public async Task<List<Topping>> GetToppings()
	{
		return await _httpClient.GetFromJsonAsync<List<Topping>>("toppings") ?? new();
	}

	public async Task<int> PlaceOrder(Order order)
	{
		var response = await _httpClient.PostAsJsonAsync("orders", order);
		var newOrderId = await response.Content.ReadFromJsonAsync<int>();
		return newOrderId;

	}

	public async Task SubscribeToNotifications(NotificationSubscription subscription)
	{
		var response = await _httpClient.PutAsJsonAsync("notifications/subscribe", subscription);
		response.EnsureSuccessStatusCode();
	}

	public async Task<PagedResult<Worker>> GetWorkersAsync(WorkerQuery query)
	{
		var queryString = BuildQueryString(new Dictionary<string, string?>
		{
			["page"] = query.Page.ToString(),
			["pageSize"] = query.PageSize.ToString(),
			["sortBy"] = query.SortBy,
			["sortDescending"] = query.SortDescending.ToString(),
			["firstName"] = query.FirstName,
			["lastName"] = query.LastName,
			["knownAs"] = query.KnownAs,
			["emailAddress"] = query.EmailAddress,
			["status"] = query.Status?.ToString(),
		});

		return await _httpClient.GetFromJsonAsync<PagedResult<Worker>>($"api/workers{queryString}") ?? new();
	}

	public async Task<Worker?> GetWorkerAsync(Guid workerId)
	{
		return await _httpClient.GetFromJsonAsync<Worker>($"api/workers/{workerId}");
	}

	public async Task<Worker> CreateWorkerAsync(Worker worker)
	{
		var response = await _httpClient.PostAsJsonAsync("api/workers", worker);
		await EnsureSuccessAsync(response);
		return await response.Content.ReadFromJsonAsync<Worker>() ?? worker;
	}

	public async Task<Worker> UpdateWorkerAsync(Worker worker)
	{
		var response = await _httpClient.PutAsJsonAsync($"api/workers/{worker.WorkerId}", worker);
		await EnsureSuccessAsync(response);
		return await response.Content.ReadFromJsonAsync<Worker>() ?? worker;
	}

	public async Task<List<WorkerLookup>> GetWorkerLookupAsync()
	{
		return await _httpClient.GetFromJsonAsync<List<WorkerLookup>>("api/workers/lookup") ?? new();
	}

	public async Task<PagedResult<Position>> GetPositionsAsync(PositionQuery query)
	{
		var queryString = BuildQueryString(new Dictionary<string, string?>
		{
			["page"] = query.Page.ToString(),
			["pageSize"] = query.PageSize.ToString(),
			["sortBy"] = query.SortBy,
			["sortDescending"] = query.SortDescending.ToString(),
			["positionNumber"] = query.PositionNumber,
			["title"] = query.Title,
			["description"] = query.Description,
			["purchaseOrder"] = query.PurchaseOrder,
			["payrollId"] = query.PayrollId,
			["status"] = query.Status?.ToString(),
		});

		return await _httpClient.GetFromJsonAsync<PagedResult<Position>>($"api/positions{queryString}") ?? new();
	}

	public async Task<Position?> GetPositionAsync(Guid positionId)
	{
		return await _httpClient.GetFromJsonAsync<Position>($"api/positions/{positionId}");
	}

	public async Task<Position> CreatePositionAsync(Position position)
	{
		var response = await _httpClient.PostAsJsonAsync("api/positions", position);
		await EnsureSuccessAsync(response);
		return await response.Content.ReadFromJsonAsync<Position>() ?? position;
	}

	public async Task<Position> UpdatePositionAsync(Position position)
	{
		var response = await _httpClient.PutAsJsonAsync($"api/positions/{position.PositionId}", position);
		await EnsureSuccessAsync(response);
		return await response.Content.ReadFromJsonAsync<Position>() ?? position;
	}

	public async Task<List<PositionLookup>> GetPositionLookupAsync()
	{
		return await _httpClient.GetFromJsonAsync<List<PositionLookup>>("api/positions/lookup") ?? new();
	}

	private static async Task EnsureSuccessAsync(HttpResponseMessage response)
	{
		if (response.IsSuccessStatusCode) return;

		if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
		{
			var errors = await response.Content.ReadFromJsonAsync<List<string>>();
			throw new ApiValidationException(errors ?? new List<string> { "The request was invalid." });
		}

		response.EnsureSuccessStatusCode();
	}

	private static string BuildQueryString(Dictionary<string, string?> parameters)
	{
		var parts = parameters
			.Where(p => !string.IsNullOrEmpty(p.Value))
			.Select(p => $"{Uri.EscapeDataString(p.Key)}={Uri.EscapeDataString(p.Value!)}");

		var joined = string.Join("&", parts);
		return joined.Length == 0 ? string.Empty : $"?{joined}";
	}
}
