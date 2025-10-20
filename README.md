
Natchanon Kueanui  
Created with ASP.NET Core 8.0 and MongoDB

---

## 🧱 Overview
This project is a RESTful API that connects to the public API [itbook.store](https://api.itbook.store)  
and provides basic authentication and "like" functionality for users.

### Features
- Register / Login system with password hashing (BCrypt)
- Fetch book data from **itbook.store API**
- Add / Get / Remove liked books per user
- MongoDB database for user and like storage
- Swagger UI for API documentation and testing

---

## ⚙️ Technologies & Libraries
| Package | Purpose |
|----------|----------|
| **MongoDB.Driver** | Connect and interact with MongoDB |
| **BCrypt.Net-Next** | Secure password hashing |
| **Swashbuckle.AspNetCore** | Generate Swagger UI for testing API |

---

## 🗄️ Database Design (MongoDB)
**Database:** `Book`  
**Collections:**  
- `users` — store user credentials  
- `likes` — store user’s favorite books  

**Example Document**

```json
// users
{
  "_id": { "$oid": "671b0ff0123abc456" },
  "username": "admin",
  "passwordHash": "$2a$11$....",
  "fullName": "Admin Tester"
}

// likes
{
  "_id": { "$oid": "671b1f909e9a111a12345678" },
  "userId": "671b0ff0123abc456",
  "isbn13": "9780596515867",
  "title": "PHP & MySQL: The Missing Manual",
  "image": "https://itbook.store/img/books/9780596515867.png"
}
