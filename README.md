# SODV2101-Final-Project-Group-B
This is the Final Project for SODV2101 - Group B.

## MenuMate
MenuMate is a Windows Forms app for small cafés. Customers order from the menu and follow their order in a Live Tracker. Owners manage the menu, move orders on the Kitchen Board and see the day's sales.

## How to run
1. Install Visual Studio 2026 with the **.NET desktop development** workload.
2. Clone this repository and open `MenuMate/MenuMate.slnx`.
3. Press **F5**.

The first time it runs, the app creates a `data` folder next to the program with `users.txt`, `menu.txt` and `orders.txt`, filled with sample data.

## Demo accounts
| Username | Password | Role |
|---|---|---|
| mike | owner123 | Owner |
| sarah | 1234 | Customer |
| tom | 1234 | Customer |

New customers can also create their own account on the login window.

## Running two windows (Live Tracker)
1. Build the solution.
2. Go to `MenuMate/bin/Debug/net10.0-windows` and open `MenuMate.exe` twice.
3. Log in as **mike** in one window and **sarah** in the other. Sarah's orders show up on Mike's Kitchen Board, and her tracker updates when Mike moves them.
