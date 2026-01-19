# Midterm
** Student Name: Robert James Langa
** Student ID: 9011009
** Student Email: rlanga1009@conestogac.on.ca
** Date: 16th October 2025
** Course: PROG2231** Programming:Microsoft Web Technologies.


## Assignment Overiew
This app was created using the MVC Pages Architecture where: 
The domain name chosen was Chicken and the Chicken.cs had properties namely:  ChickenId,Price,Breed and Quantity.
The data persists in SQLite as the when I stop the app and run in it again as I have saved some in the database for you to see there are 10 records stored
The app has 3 Controllers namely: ChickenController.cs, ContactController.cs and HomeController.cs, these were accompanied by their views which represent the UI, in the Chicken view, there is CRUD operations as per assignment instructions, the Contact view only has an Index.cshtml where it stores the Contact US page and the fields present are Name, Email and Message upon sending this, it will be displayed in the console accompanied by a confirmation of send message in the UI. In the Home view I was able to adda banner of my chicken store and a link that can take you to the Chicken Controller where you can add the fields in the model and it will be displayed in a tabular form to show what was purchased.

## Technologies used
1.NET 9 MVC
2.SQLite
3.Visual Studio Code

## Notes
1. I ensured all CRUD functionallity is possible in the Chicken Controller and Chicken View
2. I ensured I have 10 records in the database and you will see this as well.
3. I manually created a Contant Controller with it's respective view and it has GET and POST actions, it also has a form and a confirmation message is displayed upon submission. I also added a navigation link to the Contact Page in the main site navigation.


## How to Run
1.Unzip the zipped file.
2.Open the  Midterm folder using Visual Studio Code or the .sln file is you are using Visual Studio.
3.Open the terminal and type "dotnet run" to start the application

## Notes
- Tested on .NET 9.0
- Works best on Windows 11