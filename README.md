EventEase Venue Booking System

EventEase is a website that helps a company keep track of all their party venues and events. Imagine you have lots of different places where people can have weddings, birthday parties, or business meetings. EventEase helps you remember which venues are available, what events are happening, and who booked what.

The program has three main parts. First, you can add all your venues with their location, how many people fit, and a picture. Second, you can add events with the date and some details. Third, and most importantly, you can make bookings that connect a venue with an event on a specific date. This way you never double book a venue by accident.

I used ASP.NET Core MVC. We also used Entity Framework Core to talk to the database, and SQL LocalDB to store all the information. For the design, we used Bootstrap to make everything look nice and organized.

Think of it like a filing cabinet. The Models folder holds the blueprints for venues, events, and bookings. The Controllers folder has the instructions that tell the website what to do when someone clicks something. The Views folder contains all the web pages you actually see, like the list of venues or the form to create a new booking. The Data folder has the code that connects to the database and saves everything.

We have three tables in the database, which are like spreadsheets. The Venues table stores names, locations, how many people fit, and image links. The Events table stores event names, dates, and descriptions. The Bookings table connects everything together by storing which venue is booked for which event on which date.

If you want to try it yourself, first open the project in Visual Studio. Then build the solution to make sure there are no mistakes. Next, you need to create the database by running two special commands called migrations. Finally, press F5 and the website will open in your browser where you can start adding venues, events, and bookings!

EventEase solves a real problem! Before this system, people had to use paper calendars and sticky notes to remember bookings, which led to mistakes like double booking the same venue. Now everything is organized in one place, and the computer helps prevent conflicts. It makes running an event company much easier and less stressful!
