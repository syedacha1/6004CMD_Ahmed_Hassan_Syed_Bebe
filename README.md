FinanceApp MAUI: Accessibility-First Wealth Tracking
1. Application Overview
FinanceFlow is a cross-platform mobile application built using the .NET MAUI framework. It is designed to allow users to manage their personal finances through a clean, intuitive interface that prioritises high-contrast visuals and simplified navigation. The application integrates local data persistence with real-time cloud services to provide a comprehensive financial overview.

2. Motivation & Background
The motivation for this project stemmed from observing the growing digital divide affecting the elderly population. Mobile banking applications have become advanced by adding multiple new features and consitently updating the applications UI. These changes prove to be difficult for the elderly as they struggle to understand what is going on and become confused as they do not know the ways to function through the app

Seeing elders struggle to keep a clear mental tally of their spending led to the creation of FinanceFlow. The goal was to build a tool that removes the complexity of modern banking apps, providing a straightforward way to log transactions, monitor budgets, and view spending patterns. By focusing on accessibility and clarity, the app ensures that users of all ages can maintain financial independence.

3. Core Features
Real-Time Currency Conversion: Integrated with a RESTful Cloud API to provide instant GBP to USD conversions.

Visual Spending Breakdown: Utilizes the Microcharts library to transform raw data into a Donut Chart.

Budget Goal Tracking: Uses progress bars to show users exactly how much of their monthly allowance remains.

Persistent Transaction History: A robust SQLite-backed list with grouping by date.

4. Technical Architecture
The application is built on the MVVM (Model-View-ViewModel) design pattern.

MVVM Pattern: Utilises 8 distinct ViewModels to handle business logic.

Repository Pattern: A centralised DatabaseService manages all SQLite interactions.

Command Pattern: Implements IRelayCommand for asynchronous user interactions.

5. Cloud & Database Integration
Local Persistence: Uses SQLite-net-pcl for a reliable local database.

External API: Connects to the ExchangeRate-API via HttpClient to handle live JSON deserialisation.
