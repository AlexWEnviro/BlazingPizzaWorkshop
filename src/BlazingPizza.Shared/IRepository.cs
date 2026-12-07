namespace BlazingPizza.Shared;

public interface IRepository
{

	Task<List<Topping>> GetToppings();

	Task<List<PizzaSpecial>> GetSpecials();

	/// <summary>Orders placed by the current signed-in user. Scoping is enforced server-side.</summary>
	Task<List<OrderWithStatus>> GetOrdersAsync();

	/// <summary>An order belonging to the current signed-in user. Scoping is enforced server-side.</summary>
	Task<OrderWithStatus> GetOrderWithStatus(int orderId);

	Task<int> PlaceOrder(Order order);

	Task SubscribeToNotifications(NotificationSubscription subscription);

	Task<PagedResult<Worker>> GetWorkersAsync(WorkerQuery query);

	Task<Worker?> GetWorkerAsync(Guid workerId);

	Task<Worker> CreateWorkerAsync(Worker worker);

	Task<Worker> UpdateWorkerAsync(Worker worker);

	Task<List<WorkerLookup>> GetWorkerLookupAsync();

	Task<PagedResult<Position>> GetPositionsAsync(PositionQuery query);

	Task<Position?> GetPositionAsync(Guid positionId);

	Task<Position> CreatePositionAsync(Position position);

	Task<Position> UpdatePositionAsync(Position position);

	Task<List<PositionLookup>> GetPositionLookupAsync();

}
