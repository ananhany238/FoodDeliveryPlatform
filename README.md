# Food Delivery Platform

A C# console app for ordering food, managing restaurant orders and tracking drivers. Data is stored in JSON files. Built as an object-oriented programming (OOP) project.

## Team

- Anan Hany ([@ananhany238](https://github.com/ananhany238))
- Habiba Mohamed ([@HabibaMohamed225](https://github.com/HabibaMohamed225))
- Menna Mohamed ([@mennamohamed-60](https://github.com/mennamohamed-60))

## Features

- **Customer:** register or sign in, browse menus, manage a cart, check out with a promo code, view, cancel and rate orders.
- **Restaurant:** add dishes, combos and extras, and move orders through their stages.
- **Driver:** view rating and reviews, change availability, view the current order.
- **Admin:** manage drivers, restaurants and promo codes, view reviews, save data.

## OOP concepts

- **Abstraction:** `User`, `Dish` and `PromoCode` are abstract classes.
- **Inheritance:** `Customer` and `Driver` extend `User`, and `PremiumCustomer` extends `Customer`. Dish and promo types extend their base classes.
- **Polymorphism:** each dish calculates its own price, each promo its own discount, and premium customers override the delivery discount.
- **Encapsulation:** order status and driver availability change through methods that check the rules.
- **Interfaces:** `IRateable` (restaurants and drivers) and `ITrackable` (orders).

## Running the app

You need the .NET 11 SDK.

```bash
dotnet run --project FoodDeliveryPlatform.csproj
```

Or open the solution in Visual Studio and press F5.

## Order flow

1. The customer adds dishes to the cart and checks out with a delivery location (x, y).
2. The restaurant accepts the order.
3. The restaurant assigns the nearest available driver (before pickup).
4. The order goes through Preparing, Ready for pickup, Picked up and Delivered.

## Sample data

| Type | Values |
| --- | --- |
| Customers | `1` Sara Ali, `2` Mona Adel, `3` Laila Hosny (premium, 20% off delivery) |
| Drivers | `1` Omar Hassan, `2` Youssef Nabil, `3` Hady Samir |
| Restaurant | `1` Pizza Corner |
| Promo codes | `SAVE10` (10%, minimum 50), `FLAT30` (30 off, minimum 100), `FREESHIP` (free delivery) |

## Saving data

Data is saved after checkout, when you choose **Exit**, and from **Admin > Save all data**. Closing the window after other changes loses them.

The app reads and writes the copy of the data in the build output folder, for example `bin/Debug/net11.0/Data`, not the `Data` folder in the source.

## Project structure

| Folder | Contents |
| --- | --- |
| `Models` | Users, restaurants, orders, promotions, reviews |
| `Services` | Business logic and JSON storage |
| `UI` | Console menus |
| `Interfaces` | `IRateable`, `ITrackable` |
| `Exceptions` | Custom exceptions |
| `Data` | Starting JSON data |
