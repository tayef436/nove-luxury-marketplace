# OOP in Nove (for the viva)

**Encapsulation** - Fields are private; properties validate before accepting a value and throw `NoveException`.
`Product.Price` rejects values <= 0, `User.Email` rejects bad addresses, `Offer.DiscountPercent` must be 1-90, `Review.Rating` 1-5.
Files: Models/*.cs. UI code never touches a field, so an invalid object cannot exist.

**Inheritance** - `User` (abstract) -> `SuperAdmin`, `BrandOwner`, `Customer`. `BaseRepository<T>` -> Category/Product/Shop/Review/Offer repositories.
`RoleShellForm` -> `SuperAdminShell`, `AdminShell`, `CustomerShell`. `PaymentMethod` -> Cash on Delivery / bKash / Card. `PageControl` -> every page.

**Polymorphism** -
* Runtime: login calls `user.CreateShell()`; each role returns its own window. Checkout calls `payment.Validate()` without knowing whether it is cash, bKash or card. `Greeting()` and `RoleLabel` differ per role.
* Compile time (overloading): `ProductRepository.Search(string)` and `Search(ProductFilter)`; `Money.Format(decimal)` and `Format(decimal, bool)`.

**Abstraction** - `IRepository<T>`, `IPasswordHasher`, `IPricingPolicy` hide how things are done; abstract classes (`User`, `BaseRepository<T>`, `PaymentMethod`, `RoleShellForm`, `PageControl`) define what every subclass must provide.
The pricing rule (offer-aware price, commission) lives behind `IPricingPolicy`, so it can change without touching Checkout.

**Layers** - Forms (UI) -> Services (rules) -> Repositories (SQL) -> `Db` (connection). The UI contains no SQL; SQL always uses parameters; the connection string is in App.config.
