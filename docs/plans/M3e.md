# M3e dishes and location menus

Use [M3c inventory](M3c.md), M2a wire types, M2b storage and the [D1 isolated baseline](../build-plan/README.md#decisions-and-missing-inputs). This plan owns [eight API operations](../build-plan/README.md#http-operation-assignments). The U2 plan owns browser checks. Fixture loading, artwork, booking actions, guest menus and live feedback belong to M3f, M3g, M4d, M5b and M6c respectively.

## Contract and case map

The [ledger](../acceptance-ledger.md#m3e-dishes-and-location-menus) prefixes local IDs with `API-M3E-`. Follow the [dish](../build-plan/api-contract.md#dishes) and [location](../build-plan/api-contract.md#locations-tables-and-waiters) contracts.

| Operation | Local cases |
|---|---|
| `POST /dishes` | `CREATE`, `CREATE-MULTI`, `CREATE-DEFAULT`, `CREATE-BODY`, `CREATE-ENUM`, `CREATE-LOCATION` |
| `GET /dishes` | `LIST`, `PRICE-UP`, `PRICE-DOWN`, `NAME`, `EMPTY`, `POPULARITY-UP`, `POPULARITY-DOWN`, `FAILURE` |
| `GET /dishes/popular` | `POPULAR` |
| `GET /dishes/{id}` | `DETAIL`, `DETAIL-UNKNOWN`, `DETAIL-ID`, `DETAIL-ABSENT`, `DETAIL-UNLINK` |
| `PUT /dishes/{id}` | `EDIT`, `EDIT-ADD`, `EDIT-BODY`, `EDIT-ABSENT` |
| `DELETE /dishes/{id}` | `DELETE-LINKED`, `DELETE`, `DELETE-ABSENT`, `DELETE-FORCE` |
| `GET /locations/{id}/dishes` | `MENU-L`, `MENU-M`, `MENU-DIRECT`, `MENU-EDIT`, `MENU-UNLINK`, `MENU-ID`, `MENU-ABSENT` |
| `DELETE /locations/{locationId}/dishes/{dishId}` | `UNLINK`, `UNLINK-OTHER`, `UNLINK-REPEAT`, `UNLINK-LOCATION-ID`, `UNLINK-DISH-ID`, `UNLINK-ABSENT`, `UNLINK-ROLE` |

Send gateway-shaped requests to `APIHandler.Function.FunctionHandler`. Anonymous GETs and POST omit credentials. PUT and dish DELETE accept any account, including Customer C. Menu DELETE accepts Waiter membership at any location. Send account ID bearers with proxy claims `sub` and `cognito:groups`. Its registry captures `locationId` and `dishId`, with OpenAPI spelling the first parameter `id`. Directly invoke production handlers for missing path IDs only, since empty path segments cannot match.

Check status, CORS, JSON and exact properties. Use `{message}` for successful DELETEs and the [shared error rules](../build-plan/api-contract.md#client-error-rules) for rejections. Compare all fields of `Dish` on create, edit and detail. Lists return arrays of the same fields with `Fats` in place of `fats`. Never leak location links, orders or customer data.

- Bind `DishWrite` with required strings `name,description,weight,calories,proteins,fats,carbohydrates,vitamins` and array `locationIds`. Accept optional numeric `price`, nullable `imageBase64` and enum names or integers for `dishType` and `state`. Price and enums default to zero.
- Map 0/1/2 to Appetizer/MainCourse/Dessert and OnStop/Available/OutOfStock. Output labels are Appetizer, Main course, Dessert and On stop, Available, Out of stock. Undefined stored values display Unknown.
- U2 maps URL `category` and `sort` to `dishType` and `sortBy`. All dishes omits type. U2 defaults to `PopularityDescending`. Combine type name or number with case-insensitive substring `name`. Sort prices numerically. Count order lines across customers for popularity. Leave ties unspecified. Home takes up to four from the full scan-ordered popular list. Location menus resolve only specialty IDs, even with direct matches or no links. Detail uses the ID and distinguishes missing resources from failures.

## Local observations

Freeze UTC at `2030-01-07T10:00:00Z`. Reset the [fixtures](../build-plan/acceptance.md#seed-records-and-relationships) before each alternative. Link salad $12, bowl $15, platter $25 and ice $5 at L. Only ice is out of stock. M has no links. Use the specified descriptions and nutrition strings. Inject recording DynamoDB and S3 clients with synthetic settings and use real repositories. Compare [mapped rows](../build-plan/platform.md#dynamodb-schema) before and after each request. Preserve unrelated records. No queue or mail effects.

- Use `dishesTable` keyed by string `id`, numeric price and enums, string nutrition, optional image URL and the existing direct location mapping. Store the supplied green PNG at `assets/img/dishes/{id}.png` and bind its public URL to the row and response.
- Save the generated dish before linking. Append its ID once per supplied `locationsTable` key `id` in `specialtyDishIds`. Observe the saved dish on an unknown-location 404. Edits add links and leave existing ones. Unlink removes just the selected ID. Default `force` to false. Forced deletion clears all links across location pages.
- Follow every continuation, including an empty middle page. Use a catalog order different from price and popularity. For popularity only, page `ordersTable` across O (C, R, salad ×3 and bowl ×5) and OX (X, RX, salad ×1). Expect counts salad 2, bowl 1, others 0. No Orders read for `/dishes/popular`.

## Proposed implementation and checks

- Add `service/tests/Restaurant.Tests/DishTests.cs` and `DishFixture.cs`. Replace the temporary popular probe expectation in `RouteDispatchTests.cs` with a real seeded response via injected clients. Preserve literal precedence, full shape and offline Lambda coverage.
- In `service/dnapp/lambdas/api-handler/`, edit `Function.cs` and `RouteDispatcher.cs` for warm composition and replace both catalog stubs. Add `Dishes/DishHandlers.cs`, `Dishes/DishService.cs` and `Storage/DishRepository.cs` for parsing, business logic, catalog persistence and order-line reads. Reuse location access and extend `Storage/CatalogImageStore.cs`. Keep dependencies and infrastructure unchanged.

From the root use the retained SDK, Python and private VSTest temp directory. Build and run focused tests before implementation. Expect CREATE to receive 500 in place of 201 and POPULAR to return the probe. Record setup failures separately. Independently review tests before BUILD. Repeat all gates after implementation and record warnings, totals and skips, including API, worker and sender coverage.

```powershell
$env:DOTNET_ROOT = (Resolve-Path service/obj/M3d.SDK-r1).Path
$env:PATH = $env:DOTNET_ROOT + ';' + (Resolve-Path service/obj/M2c.BUILD-r3/python/tools).Path + ';' + $env:PATH
dotnet --version
dotnet restore service/Restaurant.slnx --locked-mode
dotnet build service/Restaurant.slnx --no-restore --no-incremental
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build --filter FullyQualifiedName~DishTests
dotnet test service/tests/Restaurant.Tests/Restaurant.Tests.csproj --no-build
```

## Stage procedure

M7e reconciles eight real Lambda successes. M9a replays applicable rows in the isolated deployment with disposable fixtures and verifies three anonymous gateway denials. Record UTC times, generated IDs, object reads and primary keys. Reconcile uncertain or partial writes before retries. Run [Test Garden steps 3–4](../build-plan/acceptance.md#provision-a-location-through-the-api) in order after the fresh waiter sign-in. Create, edit, list, reject linked deletion, unlink twice, read the empty menu and retained dish, delete, then verify 404. Leave location cleanup to step 5. M9c rechecks M alongside guest fallback. Local recordings establish no stage, browser or visual results.
