# SODV2101-Final-Project-Group-B
This is the Final Project for SODV2101 - Group B.

## MenuMate
MenuMate is a Windows Forms app for small cafés. Customers order from the menu and follow their order in a Live Tracker. Owners manage the menu, move orders on the Kitchen Board, see the day's sales and choose the province for the sales tax.

## How to run
1. Install Visual Studio 2026 with the **.NET desktop development** workload.
2. Clone this repository and open `MenuMate/MenuMate.slnx`.
3. Press **F5**.

The first time it runs, the app creates a `data` folder next to the program with `users.txt`, `menu.txt`, `orders.txt` and `settings.txt`, filled with sample data.

## Logins for testing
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

## Sales tax by province
The owner can choose where the café is, so MenuMate can be used in any province or territory of Canada.

1. Log in as **mike** and open the **Settings** tab.
2. Pick the province or territory and click **Save**.
3. New orders use that province's GST or HST. Orders already placed keep the tax they were charged.

The café starts in Alberta (GST 5%). The rates come from the Canada Revenue Agency:
- **GST 5%:** Alberta, British Columbia, Manitoba, Northwest Territories, Nunavut, Quebec, Saskatchewan and Yukon
- **HST 13%:** Ontario
- **HST 14%:** Nova Scotia
- **HST 15%:** New Brunswick, Newfoundland and Labrador and Prince Edward Island

Provincial sales taxes (PST and QST) are not included.

To try it, set mike's province to **Ontario**, then log in as **sarah** and add a Latte and a Croissant. The cart shows HST (13%) $1.01 and a total of $8.76, and the receipt after checkout shows the same.
