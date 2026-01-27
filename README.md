# MyFitnessBuddy - Nutritional Tracking Application

## Project Description

MyFitnessBuddy is a WPF application developed using the MVVM (Model-View-ViewModel) architecture. Its goal is to allow users to track their daily intake of calories and macronutrients (proteins, carbohydrates, fats) to achieve specific dietary goals.

The application allows users to manage a food database, build a daily meal log, and visualize progress against set goals in real-time.

## Technical Architecture

The solution strictly adheres to the separation of concerns required by the project specifications, divided into three distinct projects targeting the .NET 9.0 framework:

1.  **MyFitnessBuddy.Data**: A class library containing business entities and the data access layer (Entity Framework Core with SQLite). This project has no dependency on the graphical interface.
2.  **MyFitnessBuddy.ViewModel**: A library containing the application logic. It implements the MVVM pattern via the `INotifyPropertyChanged` interface and the use of commands (`RelayCommand`). It acts as a bridge between the data and the view without depending on WPF.
3.  **MyFitnessBuddy**: A WPF Application (View) containing only XAML code and the minimal code-behind necessary for data context initialization.

## Data Model

Persistence is handled by a local SQLite database (`carnet.db`) managed via Entity Framework Core. The model revolves around three main entities:

* **Food**: Represents a food product referenced in the database (Name, Calories, Proteins, Carbs, Fats for a standard portion).
* **ConsumedFood**: Represents an entry in the daily log. This entity is linked to a `Food` item (1-N Relation) and contains contextual information (Date, Meal Type, Weight actually consumed).
* **Goals**: Stores the user's nutritional goals. This unique entity allows for the persistence of preferences between sessions.

## Implemented Features

### Food Log Management
* View foods consumed during the current day.
* Automatic calculation of caloric totals and consumed macronutrients.
* Add food to the log with meal selection (Breakfast, Lunch, Dinner, etc.) and proportional calculation based on the quantity entered.
* Delete an entry from the log.

### Food Database Management (CRUD)
* Create new food items with their nutritional values.
* Modify values of an existing food item.
* Permanently delete a food item from the database.

### Goals Management
* Define target goals in grams for proteins, carbohydrates, and fats.
* Automatic calculation of the total caloric goal based on the entered values.
* Persistent saving of goals.

## User Interface and Extensions

The graphical interface has been harmonized to offer a fluid and modern user experience without relying on external libraries.

* **Design System**: Use of global XAML styles to standardize controls (buttons, input fields, lists).
* **Visual Feedback**: Integration of progress bars for macronutrient tracking and visual consumption indicators.
* **Ergonomics**: Adaptive modal windows (`SizeToContent`) centered on the parent interface.

## Compilation Instructions

1.  Open the solution file `MyFitnessBuddy.slnx` (or `.sln`) with Visual Studio 2022.
2.  Ensure that the ".NET Desktop Development" workload is installed.
3.  Restore NuGet packages (Entity Framework Core dependencies should load automatically).
4.  Build and run the startup project `MyFitnessBuddy` (WPF Project).
5.  The database `carnet.db` will be automatically generated at the root of the output folder upon the first launch.
