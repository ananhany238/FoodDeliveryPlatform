using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Models.Delivery;
using FoodDeliveryPlatform.Models.Orders;
using FoodDeliveryPlatform.Models.Promotions;
using FoodDeliveryPlatform.Models.Restaurants;
using FoodDeliveryPlatform.Models.Reviews;
using FoodDeliveryPlatform.Models.Users;

namespace FoodDeliveryPlatform.Services;

public class DataManager
{
    private readonly JsonFileStorage _storage;
    private readonly CustomerService _customerService;
    private readonly RestaurantService _restaurantService;
    private readonly DriverService _driverService;
    private readonly PromoService _promoService;
    private readonly OrderService _orderService;
    private readonly RatingService _ratingService;

    public DataManager(
        JsonFileStorage storage,
        CustomerService customerService,
        RestaurantService restaurantService,
        DriverService driverService,
        PromoService promoService,
        OrderService orderService,
        RatingService ratingService)
    {
        _storage = storage ?? throw new ArgumentNullException(nameof(storage));
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
        _restaurantService = restaurantService ?? throw new ArgumentNullException(nameof(restaurantService));
        _driverService = driverService ?? throw new ArgumentNullException(nameof(driverService));
        _promoService = promoService ?? throw new ArgumentNullException(nameof(promoService));
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        _ratingService = ratingService ?? throw new ArgumentNullException(nameof(ratingService));
    }

    public void SaveAll()
    {
        List<RestaurantSnapshot> restaurants = new List<RestaurantSnapshot>();

        foreach (Restaurant restaurant in _restaurantService.GetAllRestaurants())
            restaurants.Add(RestaurantToSnapshot(restaurant));

        List<OrderSnapshot> orders = new List<OrderSnapshot>();

        foreach (Order order in _orderService.GetAllOrders())
            orders.Add(OrderToSnapshot(order));

        _storage.Save("customers.json", _customerService.GetAllCustomers());
        _storage.Save("drivers.json", _driverService.GetAllDrivers());
        _storage.Save("restaurants.json", restaurants);
        _storage.Save("promos.json", _promoService.GetAllPromoCodes());
        _storage.Save("orders.json", orders);
        _storage.Save("reviews.json", _ratingService.GetAllReviews());
    }

    public void LoadAll()
    {
        _customerService.LoadCustomers(_storage.Load<Customer>("customers.json"));
        _driverService.LoadDrivers(_storage.Load<Driver>("drivers.json"));
        LoadRestaurants();
        _promoService.LoadPromoCodes(_storage.Load<PromoCode>("promos.json"));
        LoadOrders();
        _ratingService.LoadReviews(_storage.Load<Review>("reviews.json"));
    }

    private void LoadRestaurants()
    {
        List<RestaurantSnapshot> snapshots = _storage.Load<RestaurantSnapshot>("restaurants.json");

        try
        {
            foreach (RestaurantSnapshot snapshot in snapshots)
            {
                Restaurant restaurant = new Restaurant(snapshot.Id, snapshot.Name, snapshot.Address, new Location(snapshot.X, snapshot.Y));

                foreach (ExtraSnapshot extra in snapshot.Extras)
                    restaurant.Menu.AddExtra(new Extra(extra.Id, extra.Name, extra.Price));

                foreach (DishSnapshot dish in snapshot.Dishes)
                    restaurant.Menu.AddDish(DishFromSnapshot(dish, restaurant));

                _restaurantService.AddRestaurant(restaurant);
            }
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            throw new StorageException("restaurants.json contains invalid data: " + ex.Message);
        }
    }

    private void LoadOrders()
    {
        List<OrderSnapshot> snapshots = _storage.Load<OrderSnapshot>("orders.json");
        List<Order> orders = new List<Order>();

        try
        {
            foreach (OrderSnapshot snapshot in snapshots)
            {
                Customer customer = _customerService.GetCustomer(snapshot.CustomerId);

                Restaurant restaurant = _restaurantService.GetRestaurantById(snapshot.RestaurantId)
                    ?? throw new StorageException("Order " + snapshot.Id + " refers to a restaurant that does not exist.");

                Driver? driver = null;

                if (snapshot.DriverId != null)
                    driver = _driverService.GetDriver(snapshot.DriverId.Value);

                PromoCode? promo = null;

                if (snapshot.PromoCode != null)
                    promo = _promoService.GetPromoCode(snapshot.PromoCode);

                List<OrderItem> items = new List<OrderItem>();

                foreach (OrderItemSnapshot item in snapshot.Items)
                    items.Add(new OrderItem(item.Id, item.DishId, item.DishName, item.Quantity, item.SelectedSize, item.UnitPrice));

                Order order = new Order(
                    snapshot.Id,
                    customer,
                    restaurant,
                    driver,
                    items,
                    snapshot.Status,
                    snapshot.CreatedAt,
                    promo,
                    snapshot.DeliveryFee,
                    snapshot.DiscountAmount,
                    snapshot.CancellationFee);

                if (snapshot.DeliveryX != null && snapshot.DeliveryY != null)
                    order.SetDeliveryLocation(new Location(snapshot.DeliveryX.Value, snapshot.DeliveryY.Value));

                orders.Add(order);
            }
        }
        catch (Exception ex) when (ex is ArgumentException
            or InvalidOperationException
            or InvalidOrderStatusException
            or InvalidPromoCodeException
            or DriverNotFoundException)
        {
            throw new StorageException("orders.json contains invalid data: " + ex.Message);
        }

        _orderService.LoadOrders(orders);
    }

    private static OrderSnapshot OrderToSnapshot(Order order)
    {
        OrderSnapshot snapshot = new OrderSnapshot
        {
            Id = order.Id,
            CustomerId = order.Customer.Id,
            RestaurantId = order.Restaurant.Id,
            DriverId = order.Driver?.Id,
            Status = order.Status,
            CreatedAt = order.CreatedAt,
            PromoCode = order.AppliedPromoCode?.Code,
            DeliveryFee = order.DeliveryFee,
            DiscountAmount = order.DiscountAmount,
            CancellationFee = order.CancellationFee,
            DeliveryX = order.DeliveryLocation?.X,
            DeliveryY = order.DeliveryLocation?.Y
        };

        foreach (OrderItem item in order.Items)
        {
            snapshot.Items.Add(new OrderItemSnapshot
            {
                Id = item.Id,
                DishId = item.DishId,
                DishName = item.DishName,
                Quantity = item.Quantity,
                SelectedSize = item.SelectedSize,
                UnitPrice = item.UnitPrice
            });
        }

        return snapshot;
    }

    private static RestaurantSnapshot RestaurantToSnapshot(Restaurant restaurant)
    {
        RestaurantSnapshot snapshot = new RestaurantSnapshot
        {
            Id = restaurant.Id,
            Name = restaurant.Name,
            Address = restaurant.Address,
            X = restaurant.Location.X,
            Y = restaurant.Location.Y
        };

        foreach (Dish dish in restaurant.Menu.Dishes)
            snapshot.Dishes.Add(DishToSnapshot(dish));

        foreach (Extra extra in restaurant.Menu.Extras)
            snapshot.Extras.Add(new ExtraSnapshot { Id = extra.Id, Name = extra.Name, Price = extra.Price });

        return snapshot;
    }

    private static DishSnapshot DishToSnapshot(Dish dish)
    {
        DishSnapshot snapshot = new DishSnapshot { Id = dish.Id, Name = dish.Name };

        if (dish is RegularDish regular)
        {
            snapshot.Kind = "regular";
            snapshot.BasePrice = regular.BasePrice;
        }
        else if (dish is CustomizableDish customizable)
        {
            snapshot.Kind = "customizable";
            snapshot.SmallPrice = customizable.SmallPrice;
            snapshot.MediumPrice = customizable.MediumPrice;
            snapshot.LargePrice = customizable.LargePrice;
        }
        else if (dish is ComboDish combo)
        {
            snapshot.Kind = "combo";
            snapshot.DiscountPercent = combo.DiscountPercent;

            foreach (Dish item in combo.Items)
                snapshot.ItemIds.Add(item.Id);
        }
        else
        {
            throw new StorageException("Unknown dish type: " + dish.GetType().Name);
        }

        return snapshot;
    }

    private static Dish DishFromSnapshot(DishSnapshot snapshot, Restaurant restaurant)
    {
        switch (snapshot.Kind)
        {
            case "regular":
                return new RegularDish(snapshot.Id, restaurant.Id, snapshot.Name, snapshot.BasePrice);

            case "customizable":
                return new CustomizableDish(snapshot.Id, restaurant.Id, snapshot.Name, snapshot.SmallPrice, snapshot.MediumPrice, snapshot.LargePrice);

            case "combo":
                List<Dish> items = new List<Dish>();

                foreach (int itemId in snapshot.ItemIds)
                {
                    Dish item = restaurant.Menu.FindDishById(itemId)
                        ?? throw new StorageException("Combo " + snapshot.Id + " refers to a dish that does not exist.");
                    items.Add(item);
                }

                return new ComboDish(snapshot.Id, restaurant.Id, snapshot.Name, items, snapshot.DiscountPercent);

            default:
                throw new StorageException("Unknown dish kind '" + snapshot.Kind + "' in restaurants.json.");
        }
    }
}