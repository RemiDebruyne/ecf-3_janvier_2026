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

- `/Books`: Récupère tous les livres
  - **Verb:** `GET`
  - **Response:** `200: OK`
  - **Response type:** `List<BookDto>`

- `/Books/{id}`: Récupère un livre par Id
  - **Verb:** `GET`
  - **Route Parameters:**
    - `id: Guid`
  - **Response:**
    - `200: OK`
    - `404: NotFound`
  - **Response type:** `BookDto`

- `/Books/search`: Récupère une liste de livres dont le titre, l'autheur ou l'ISBN contient `term`
  - **Verb:** `GET`
  - **Query Parameters:**
    - `term: string`
  - **Response:** `200: OK`
  - **Response type:** `List<BookDto>`

- `/Books/category/{category}`: Récupère tous les livres d'une catégorie
  - **Verb:** `GET`
  - **Route Parameters:**
    - `category: string`
  - **Response:** `200: OK`
  - **Response type:** `List<BookDto>`

- `/Books`: Créer un livre
  - **Verb:** `POST`
  - **Body:**
    - `CreateBookDto`
  - **Response:** `201: Created`
  - **Response type:** `BookDto`

- `/Books/{id}`: Update un livre
  - **Verb:** `PUT`
  - **Route Parameters:**
    - `id: Guid`
  - **Body:**
    - `UpdateBookDto`
  - **Response:**
    - `200: OK`
    - `404: NotFound`
  - **Response type:** `BookDto`

- `/Books/{id}`: Supprime un livre
  - **Verb:** `DELETE`
  - **Route Parameters:**
    - `id: Guid`
  - **Response:**
    - `204: NoContent`
    - `404: NotFound`
  - **Response type:** `void`

- `/Books/{id}/decrement-availability`: Décrémente la disponibilité d'un livre
  - **Verb:** `POST`
  - **Route Parameters:**
    - `id: Guid`
  - **Response:**
    - `200: OK`
    - `400: BadRequest`
  - **Response type:** `void`

- `/Books/{id}/increment-availability`: Incrémente la disponibilité d'un livre
  - **Verb:** `POST`
  - **Route Parameters:**
    - `id: Guid`
  - **Response:**
    - `200: OK`
    - `400: BadRequest`
  - **Response type:** `void`

## LOAN_SERVICE

- `/Loans`: Récupère tous les emprunts
  - **Verb:** GET
  - **Response:** `200: OK`
  - **Type:** `List<LoanDto>`

- `/Loans/{id}`: Récupère un emprunt par Id
  - **Verb:** GET
  - **Route Parameters:**
    - `id: Guid`
  - **Response:**
    - `200: OK`
    - `404: NotFound`
  - **Type:** `LoanDto`

- `/Loans/user/{userId}`: Récupère tous les emprunts d'un utilisateur par Id d'utilisateur
  - **Verb:** GET
  - **Route Parameters:**
    - `userId: Guid`
  - **Response:** `200: OK`
  - **Type:** `List<LoanDto>`

- `/Loans/overdue`:  Récupère la liste des emprunts dont la date de retour est dépassée
  - **Verb:** GET
  - **Response:** `501: Not Implemented`
  - **Type:** `List<LoanDto>`

- `/Loans`: Créer un emprunt
  - **Verb:** POST
  - **Body:**
    - `CreateLoanDto`
  - **Response:** `501: Not Implemented`
  - **Type:** `LoanDto`

- `/Loans/{id}/return`: Update un emprunt
  - **Verb:** PUT
  - **Route Parameters:**
    - `id: Guid`
  - **Response:** `501: Not Implemented`
  - **Type:** `LoanDto`

## USER_SERVICE

- `/Users`: Récupère tous les utilisateurs
  - **Verb:** `GET`
  - **Authorization:** `Admin, Librarian`
  - **Response:** `200: OK`
  - **Type:** `List<UserDto>`

- `/Users/{id}`: Récupère un utilisateur par Id
  - **Verb:** `GET`
  - **Authorization:** `Authenticated`
  - **Route Parameters:**
    - `id: Guid`
  - **Response:**
    - `200: OK`
    - `404: NotFound`
  - **Type:** `UserDto`

- `/Users/register`: Créer un utilisateur 
  - **Verb:** `POST`
  - **Authorization:** `Anonymous`
  - **Body:**
    - `CreateUserDto`
  - **Response:**
    - `201: Created`
    - `400: BadRequest`
  - **Type:** `UserDto`

- `/Users/login`: Authentifie un utilisateur
  - **Verb:** `POST`
  - **Authorization:** `Anonymous`
  - **Body:**
    - `LoginDto`
  - **Response:**
    - `200: OK`
    - `401: Unauthorized`
  - **Type:** `LoginResponseDto`

- `/Users/{id}`: Update un utilisateur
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

- `/Users/{id}`: Supprime un utilisateur
  - **Verb:** `DELETE`
  - **Authorization:** `Admin`
  - **Route Parameters:**
    - `id: Guid`
  - **Response:**
    - `204: NoContent`
    - `404: NotFound`
  - **Type:** `void`
