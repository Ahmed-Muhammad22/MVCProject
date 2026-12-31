MVC Web Application 

Employees, Departments, and User Management System

1. Introduction

This project is a web application developed using the MVC (Model–View–Controller) architecture.
The system is designed to manage employees, departments, and users efficiently through CRUD (Create, Read, Update, Delete) operations.
It also includes authentication, role-based authorization, and a password reset feature to ensure both functionality and security.

⸻

2. System Features

a. CRUD Operations
 • Employees:
Users can create, view, update, and delete employee records.
 • Departments:
Admins can manage department data using full CRUD operations.
 • Users and Admins:
The system also allows management of users and admins through CRUD operations.
Admins can add new users, update their information, delete inactive accounts, and assign roles (User or Admin).

⸻

b. User Roles and Authorization
 • The application has two main roles:
 1. Admin:
 • Full access to all system functionalities.
 • Can manage employees, departments, and users.
 • Has the authority to assign or change roles between User and Admin.
 2. User:
 • Limited access to system features.
 • Can view data and perform basic operations allowed by the admin.

When a person logs in with a normal account, they are assigned the User role automatically.
If the login is done with an account that has the Admin role, the system grants full administrative privileges.

⸻

c. Authentication System
 • The system uses a secure login process to verify users.
 • Accounts are created through registration or by an admin.
 • Role-based authentication ensures that each user only accesses allowed sections.

⸻

d. Password Reset Feature
 • A “Forgot Password” option allows users to recover their accounts securely.
 • The system sends a reset link or confirmation email to verify the user’s identity.
 • This feature improves security and provides a better user experience.
