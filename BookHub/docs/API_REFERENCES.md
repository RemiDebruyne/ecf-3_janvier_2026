# API_REFERENCES

**base_route**: `host/api`
**local_port (may vary if you used docker compose)**:

- catalog_service:
  - https: 65322
  - http: 65324
- loan_service:
  - https: 65323
  - http: 65327
- user_service:
  - https: 65321
  - http: 65325

## CATALOG_SERVICE

- `/Books`
  - **Verb:** `GET`
  - **Response:** `200: OK`
  - **Response type:** `List<BookDto>`

- `/Books/{id}`
  - **Verb:** `GET`
  - **Route Parameters:**
    - `id: Guid`
  - **Response:**
    - `200: OK`
    - `404: NotFound`
  - **Response type:** `BookDto`

- `/Books/search`
  - **Verb:** `GET`
  - **Query Parameters:**
    - `term: string`
  - **Response:** `200: OK`
  - **Response type:** `List<BookDto>`

- `/Books/category/{category}`
  - **Verb:** `GET`
  - **Route Parameters:**
    - `category: string`
  - **Response:** `200: OK`
  - **Response type:** `List<BookDto>`

- `/Books`
  - **Verb:** `POST`
  - **Body:**
    - `CreateBookDto`
  - **Response:** `201: Created`
  - **Response type:** `BookDto`

- `/Books/{id}`
  - **Verb:** `PUT`
  - **Route Parameters:**
    - `id: Guid`
  - **Body:**
    - `UpdateBookDto`
  - **Response:**
    - `200: OK`
    - `404: NotFound`
  - **Response type:** `BookDto`

- `/Books/{id}`
  - **Verb:** `DELETE`
  - **Route Parameters:**
    - `id: Guid`
  - **Response:**
    - `204: NoContent`
    - `404: NotFound`
  - **Response type:** `void`

- `/Books/{id}/decrement-availability`
  - **Verb:** `POST`
  - **Route Parameters:**
    - `id: Guid`
  - **Response:**
    - `200: OK`
    - `400: BadRequest`
  - **Response type:** `void`

- `/Books/{id}/increment-availability`
  - **Verb:** `POST`
  - **Route Parameters:**
    - `id: Guid`
  - **Response:**
    - `200: OK`
    - `400: BadRequest`
  - **Response type:** `void`

## LOAN_SERVICE

- `/Loans`
  - **Verb:** GET
  - **Response:** `200: OK`
  - **Type:** `List<LoanDto>`

- `/Loans/{id}`
  - **Verb:** GET
  - **Route Parameters:**
    - `id: Guid`
  - **Response:**
    - `200: OK`
    - `404: NotFound`
  - **Type:** `LoanDto`

- `/Loans/user/{userId}`
  - **Verb:** GET
  - **Route Parameters:**
    - `userId: Guid`
  - **Response:** `200: OK`
  - **Type:** `List<LoanDto>`

- `/Loans/overdue`
  - **Verb:** GET
  - **Response:** `501: Not Implemented`
  - **Type:** `List<LoanDto>`

- `/Loans`
  - **Verb:** POST
  - **Body:**
    - `CreateLoanDto`
  - **Response:** `501: Not Implemented`
  - **Type:** `LoanDto`

- `/Loans/{id}/return`
  - **Verb:** PUT
  - **Route Parameters:**
    - `id: Guid`
  - **Response:** `501: Not Implemented`
  - **Type:** `LoanDto`

## USER_SERVICE

- `/Users`
  - **Verb:** `GET`
  - **Authorization:** `Admin, Librarian`
  - **Response:** `200: OK`
  - **Type:** `List<UserDto>`

- `/Users/{id}`
  - **Verb:** `GET`
  - **Authorization:** `Authenticated`
  - **Route Parameters:**
    - `id: Guid`
  - **Response:**
    - `200: OK`
    - `404: NotFound`
  - **Type:** `UserDto`

- `/Users/register`
  - **Verb:** `POST`
  - **Authorization:** `Anonymous`
  - **Body:**
    - `CreateUserDto`
  - **Response:**
    - `201: Created`
    - `400: BadRequest`
  - **Type:** `UserDto`

- `/Users/login`
  - **Verb:** `POST`
  - **Authorization:** `Anonymous`
  - **Body:**
    - `LoginDto`
  - **Response:**
    - `200: OK`
    - `401: Unauthorized`
  - **Type:** `LoginResponseDto`

- `/Users/{id}`
  - **Verb:** `PUT`
  - **Authorization:** `Authenticated`
  - **Route Parameters:**
    - `id: Guid`
  - **Body:**
    - `UpdateUserDto`
  - **Response:**
    - `200: OK`
    - `404: NotFound`
  - **Type:** `UserDto`

- `/Users/{id}`
  - **Verb:** `DELETE`
  - **Authorization:** `Admin`
  - **Route Parameters:**
    - `id: Guid`
  - **Response:**
    - `204: NoContent`
    - `404: NotFound`
  - **Type:** `void`
