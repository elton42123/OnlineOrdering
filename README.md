# Online Ordering Program - W04 Assignment

This project is a C# console application for the **W04 Online Ordering Program (Foundation #2)** assignment in CSE210.

---

## Overview

The program demonstrates the use of **encapsulation**, **abstraction**, and **class composition** by modeling an online product ordering system. It includes the following classes:

- **Product** — stores product details and calculates total cost.
- **Customer** — stores customer name and address.
- **Address** — stores street, city, state/province, and country information.
- **Order** — contains a list of products and a customer, calculates total order cost including shipping, and generates packing and shipping labels.

---

## Features

- Calculates total price with shipping cost based on customer location (USA or international).
- Generates packing labels listing product names and IDs.
- Generates shipping labels listing customer name and full address.
- Demonstrates encapsulation by keeping all member variables private.
- Organized with each class in its own file.

---

## How to Run

1. Open the solution/project in your C# IDE (e.g., Visual Studio).
2. Build the project to compile all classes.
3. Run the `Program.cs` file. The console will display:
   - Packing labels
   - Shipping labels
   - Total cost for each order

---

## Screenshot

A screenshot of the program output is included in the `/screenshots` folder for reference.

---

## Author

[Your Name]

