<div align="center">

# Car Rental Management System

A console-based car rental application developed with C# and .NET, designed around object-oriented programming principles.

</div>

---

## Overview

Car Rental Management System is a console application that models the basic operations of a car rental company.

The system allows users to manage customers, view available vehicles, calculate rental prices, create reservations, complete vehicle returns and review operational statistics.

The project was developed to practice object-oriented programming, business rule implementation and structured application design.

---

## Features

* List available vehicles
* Filter vehicles by segment
* Add local and international customers
* View customer information
* Calculate rental prices
* Apply segment-based pricing
* Apply transmission-based price differences
* Apply institution and title-based discounts
* Prevent overlapping reservations
* Validate winter tire requirements
* Validate international driving licence requirements
* Create and cancel reservations
* Complete vehicle return operations
* Calculate late return fees
* Update vehicle mileage
* Calculate total revenue
* Display system statistics
* Record operations in log files

---

## Main Menu

```text
1 - List Available Vehicles
2 - Calculate Price
3 - Create Reservation
4 - Return Vehicle
5 - List Reservations
6 - List Customers
7 - Add New Customer
8 - View Statistics
9 - Cancel Reservation
0 - Exit
```

---

## Project Structure

```text
AracKiralama/
│
├── Program.cs
│   └── Console menu and user interaction
│
├── KiralamaServisi.cs
│   └── Rental, pricing and reservation operations
│
├── VeriDepo.cs
│   └── Vehicle, customer, pricing and reservation data
│
├── Arac.cs
│   └── Vehicle information and availability
│
├── AracModeli.cs
│   └── Brand, model and transmission information
│
├── Musteri.cs
│   └── Base customer class
│
├── YerliMusteri.cs
│   └── Local customer implementation
│
├── YabanciMusteri.cs
│   └── International customer implementation
│
├── Rezervasyon.cs
│   └── Reservation and fee calculations
│
├── SegmentFiyati.cs
│   └── Segment-based pricing rules
│
├── ProtokolIndirimi.cs
│   └── Institution and title-based discounts
│
├── AracKiralama.csproj
└── AracKiralama.sln
```

---

## Object-Oriented Programming Concepts

### Encapsulation

Class fields are protected from direct access and managed through properties and validation rules.

This approach helps maintain data consistency and prevents invalid values from being assigned to objects.

### Inheritance

`YerliMusteri` and `YabanciMusteri` inherit common properties and behaviours from the `Musteri` base class.

```text
Musteri
├── YerliMusteri
└── YabanciMusteri
```

### Polymorphism

Customer-specific information is handled differently depending on the customer type.

Local customers use national identity information, while international customers use passport and international driving licence information.

### Method Overriding

Derived classes override virtual methods from the base class to provide customer-specific behaviour.

### Static Members

Static fields and properties are used to track values such as the total number of vehicles, customers and reservations.

### Constructor Overloading

Classes can be created using different constructor combinations depending on the available data.

---

## Pricing Logic

The rental price is calculated based on several factors:

* Vehicle segment
* Daily rental price
* Rental duration
* Transmission type
* Customer institution
* Customer title
* Available protocol discounts
* Late return duration

The system evaluates the applicable rules before calculating the final rental amount.

---

## Reservation Validation

Before creating a reservation, the system checks whether:

* The customer exists
* The vehicle is available
* The selected dates overlap with another reservation
* The start and end dates are valid
* The customer's driving licence is valid
* An international customer has the required licence
* Winter tyres are available when required

If a condition is not satisfied, the reservation is rejected and an explanatory message is shown.

---

## Statistics

The application can display:

* Total number of vehicles
* Number of available vehicles
* Number of rented vehicles
* Total number of customers
* Number of active reservations
* Revenue from completed reservations

---

## Logging

Important operations are written to text-based log files.

Logged operations include:

* Customer creation
* Reservation creation
* Reservation cancellation
* Vehicle return
* Mileage updates
* Late return fee calculations

Example:

```text
2026-07-12 14:30:25 | RESERVATION CREATED | Customer: Ürün Asar | Vehicle: 06 ABC 123
```

---

## Technologies

| Technology          | Purpose                     |
| ------------------- | --------------------------- |
| C#                  | Application development     |
| .NET 10             | Application runtime         |
| Console Application | User interface              |
| LINQ                | Data filtering and querying |
| File I/O            | Logging operations          |
| Git                 | Version control             |
| GitHub              | Source code hosting         |

---

## Installation

### Requirements

* .NET 10 SDK
* Git
* Visual Studio, Visual Studio Code or JetBrains Rider

### Clone the repository

```bash
git clone https://github.com/urunas/AracKiralama.git
```

### Open the project directory

```bash
cd AracKiralama
```

### Run the application

```bash
dotnet run
```

The project can also be opened through the `AracKiralama.sln` file.

---

## Learning Outcomes

This project was created to practise:

* Object-oriented programming
* Class and object design
* Encapsulation
* Inheritance
* Polymorphism
* Method overriding
* Constructor overloading
* Collections
* LINQ queries
* Date and time operations
* File operations
* Validation rules
* Business logic implementation

---

## Possible Improvements

* SQLite or SQL Server integration
* Entity Framework Core
* Authentication and user roles
* Vehicle management interface
* Customer update operations
* Advanced reservation filtering
* Invoice generation
* PDF report generation
* Unit tests
* Desktop or web-based user interface

---

## Author

**Ürün Asar**

GitHub: [urunas](https://github.com/urunas)

---

This project was developed for educational and portfolio purposes.
