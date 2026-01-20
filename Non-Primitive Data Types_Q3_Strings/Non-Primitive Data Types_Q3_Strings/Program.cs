// To test out your code , comment the other parts and uncomment the part you want to test.
//To comment a part, select the part and press Ctrl + K + C
//To uncomment a part, select the part and press Ctrl + K + U
//Press Ctrl + F5 to run the code.
using System.Linq;



//Part 1
//Create a program so that it concatenates three strings and then outputs the result in uppercase.
//Hint: You can use the ToUpper() method to convert a string to uppercase.
//Hint: You can use the Console.WriteLine() method to output the result.
string str1 = "Michael";
string str2 = "Troy";
string str3 = "Bolton";
Console.WriteLine(string.Concat(str1.ToUpper(), str2.ToUpper(), str3.ToUpper()));


//Part 2
//Create a program so that it concatenates three strings and then outputs the result in lowercase.
//Hint: You can use the ToLower() method to convert a string to lowercase.
//Hint: You can use the Console.WriteLine() method to output the result.
Console.WriteLine(string.Concat(str1.ToLower(), str2.ToLower(), str3.ToLower()));

//Part 3
//Write a program to find the length of a string.
//Hint: You can use the Length property to find the length of a string.
//Hint: You can use the Console.WriteLine() method to output the result.
Console.WriteLine(str1.Length);


//Part 4
//Write a program to find the index of a character in a string.
//Hint: You can use the IndexOf() method to find the index of a character in a string.
//Hint: You can use the Console.WriteLine() method to output the result.
Console.WriteLine(str1.IndexOf("h")); // string have IndexOf but array dont.

//Part 5
//Write a program to find the index of a character in a string starting from a specified position.
//Hint: You can use the IndexOf() method to find the index of a character in a string starting from a specified position.
//Hint: You can use the Console.WriteLine() method to output the result.
Console.WriteLine(str1.IndexOf("l", 2)); //str1.IndexOf(char, start pos)

//Part 6
//Write a program to count the occurrences of a specific character in a string.
//Hint: You can use the Count() method to count the occurrences of a specific character in a string.
//Hint: You can use the Console.WriteLine() method to output the result.
Console.WriteLine(str1.Count(letter => letter == 'l')); //have to include System.Linq at the start ("" for string. '' for char)


//Part 7
//Write a program to replace a character in a string with another character.
//Hint: You can use the Replace() method to replace a character in a string with another character.
//Hint: You can use the Console.WriteLine() method to output the result.
Console.WriteLine(str1.Replace("i", "o")); // Replace does not change the original string, itself is a new string

//Part 8
//Write a program to remove a character from a string.
//Hint: You can use the Remove() method to remove a character from a string.
//Hint: You can use the Console.WriteLine() method to output the result.
Console.WriteLine(str1.Remove(3, 1)); //Remove (position, number of char) of the string

//Part 9
//Write a program to replace all occurrences of a specific character in a string with another character.
//Hint: You can use the Replace() method to remove all occurrences of a specific character from a string.
//Hint: You can use the Console.WriteLine() method to output the result.
Console.WriteLine(str1.Replace("i", "a")); //Replace i with a

//Part 10
//Write a program to extract a substring from a string.
//Hint: You can use the Substring() method to extract a substring from a string.
//Hint: You can use the Console.WriteLine() method to output the result.
Console.WriteLine(str1.Substring(2)); //Extract a substring (from pos, number of char)

//Part 11
//Write a program to extract a substring from a string starting from a specified position.
//Hint: You can use the Substring() method to extract a substring from a string starting from a specified position.
//Hint: You can use the Console.WriteLine() method to output the result.
Console.WriteLine(str1.Substring(2, 4)); //Extract a substring (from pos, number of char)

//Part 12
//Write a program to remove leading and trailing whitespace from a string.
//Hint: You can use the Trim() method to remove leading and trailing whitespace from a string.
//Hint: You can use the Console.WriteLine() method to output the result.
Console.WriteLine(str1.Trim());

//Part 13 
//Write a program to parse a string to a number.
//Hint: You can use the Parse() method to parse a string to a number.
//Hint: You can use the Console.WriteLine() method to output the result.
string numString = "123";
Console.WriteLine(int.Parse(numString)); //have to declare the type you are parsing to, will throw error if the string is not parsable, so maybe use TryParse()

//Part 14
//Write a program to convert a number to a string.
//Hint: You can use the ToString() method to convert a number to a string.
//Hint: You can use the Console.WriteLine() method to output the result.
int number = 12345;
Console.WriteLine(number.ToString());


//////////////////Formating////////////////////


// Part 1

// You're organizing a team outing and need to print personalized event invitations.
// Develop a C# program that uses placeholders to create customized invitations.
// Replace the placeholders with the recipient's name, event date, and current time.
// Hint: Use composite formatting with placeholders to create personalized invitations.
// Test Data:
// Recipient's name: Alice
// Event date: January 15, 2025
// Expected Output:
// Hello, Alice! You're invited to our team outing on January 15, 2025. The event starts at 09:00.
string recipientName = "Alice";
string eventDate = "January 15, 2025";
string currentTime = DateTime.Now.ToString();
Console.WriteLine($"Hello, {recipientName}! It is currently {currentTime}, you're invited to our team outing on {eventDate}. The event starts at 09:00.");




// Part 2

// Imagine you're managing an online store and need to send order confirmation emails.
// Write a C# program that utilizes placeholders to generate order confirmation emails.
// Fill in the placeholders with the customer's name, order ID, and purchase details.
// Hint: Use composite formatting with placeholders to generate order confirmation emails.
// Test Data:
// Customer's name: John Doe
// Order ID: 123456
// Purchase details: 2 x T-shirts, 3 x Jeans
// Expected Output:
// Dear John Doe, your order (ID: 123456) has been confirmed. You've purchased: 2 x T-shirts, 3 x Jeans.
string customerName = "John Doe";
int orderID = 123456;
string purchaseDetail = "2 x T-shirts, 3x Jeans";
Console.WriteLine($"Dear {customerName}, your order (ID: {orderID}) has been confirmed. You've purchased: {purchaseDetail}.");




// Part 3

// Picture yourself developing a task management application and need to display task reminders.
// Create a C# program that employs placeholders to format task reminder messages.
// Populate the placeholders with the task name, due date, and priority level.
// Hint: Use composite formatting with placeholders to format task reminder messages.
// Test Data:
// Task name: Complete Project Proposal
// Due date: May 10, 2025
// Priority level: High
// Expected Output:
// Reminder: Complete Project Proposal is due on May 10, 2025. Priority: High.
string taskName = "Complete Project Proposal";
string dueDate = "May 10, 2025";
string priorityLevel = "High";
Console.WriteLine($"Complete {taskName} is due on {dueDate}. Priority: {priorityLevel}.");



// Part 4

// You're working on a scheduling application and need to generate event reminders.
// Develop a C# program that utilizes placeholders to format event reminder notifications.
// Fill in the placeholders with the event title, location, and start time.
// Hint: Use composite formatting with placeholders to format event reminder notifications.
// Test Data:
// Event title: Team Meeting
// Location: Conference Room A
// Start time: 10:00 AM
// Expected Output:
// Reminder: Team Meeting at Conference Room A starts at 10:00 AM.
string eventTitle = "Team Meeting";
string location = "Conference Room A";
string startTime = "10:00 AM";
Console.WriteLine($"{eventTitle} at {location} starts at {startTime}.");




// Part 5

// Imagine you're designing a travel app and need to provide flight departure information.
// Write a C# program that employs placeholders to format flight departure notifications.
// Populate the placeholders with the flight number, departure airport, and scheduled time.
// Hint: Use composite formatting with placeholders to format flight departure notifications.
// Test Data:
// Flight number: ABC123
// Departure airport: JFK International Airport
// Scheduled time: 08:30 AM
// Expected Output:
// Flight ABC123 departing from JFK International Airport is scheduled for 08:30 AM.
string flightNum = "ABC123";
string depAirport = "JFK International Airport";
string scheduledTime = "08:30 AM";
Console.WriteLine($"Flight {flightNum} departing from {depAirport} is scheduled for {scheduledTime}.");




// Part 6

// You're developing a messaging application and want to greet the user.
// Write a C# program that asks the user to enter their name.
// Then, use interpolation to display a personalized greeting message.
// Hint: Use the Console.ReadLine() method to get user input and string interpolation to format the message.
// Test Data:
// Enter your name: Alice
// Expected Output:
// Hello, Alice! Welcome to our messaging app.
Console.WriteLine("Enter your name: ");
string nameEntered = Console.ReadLine();
Console.WriteLine($"Hello, {nameEntered}! Welcome to our messaging app.");




// Part 7

// You're organizing a fantasy-themed event and need to print custom badges for the participants.
// Develop a C# program that prompts the user to enter their character's name and class.
// Then, concatenate the name and class, and print the result.
// Hint: Use the + operator to concatenate strings and the Console.WriteLine() method to print the result.
// Test Data:
// Character's name: Legolas
// Character's class: Archer
// Expected Output:
// Custom Badge: Legolas the Archer
string charName = "Legolas";
string charClass = "Archer";
string fullName = charName + " " + charClass;
Console.WriteLine(fullName);




// Part 8

// Picture yourself managing a music playlist and need to display the total duration of a song.
// Write a C# program that calculates and formats the total duration of a song in minutes and seconds.
// Prompt the user to enter the song's duration in seconds.
// Then, calculate the minutes and seconds and display the formatted duration.
// Hint: Use integer division and modulus to separate minutes and seconds, and composite formatting to display them.
// Test Data:
// Enter the song's duration in seconds: 245
// Expected Output:
// Song Duration: 4 minutes 5 seconds
Console.WriteLine("Enter the song's duration in seconds: ");
int duration = int.Parse(Console.ReadLine());
int minute = duration / 60;
int second = duration % 60;
Console.WriteLine($"Song Duration: {minute} minutes {second} seconds.");




// Part 9

// Imagine you're developing a recipe app and want to display the serving size.
// Create a C# program that formats and displays the serving size of a recipe.
// Prompt the user to enter the number of servings.
// Then, display the serving size aligned to the right with a width of 5 characters.
// Hint: Use composite formatting with alignment to display the serving size.
// Test Data:
// Enter the number of servings: 8
// Expected Output:
// Serving Size:     8
Console.WriteLine("Enter the number of servings: ");
int servingSize = int.Parse(Console.ReadLine());
Console.WriteLine("Serving Size: {0,5}", servingSize); // {0,5}  0:first arg after the string, 5 is the width, can be negative to make it left-aligned




// Part 10

// You're designing a finance application and need to show the current account balance.
// Develop a C# program that formats and displays the account balance.
// Prompt the user to enter the account balance.
// Then, display the balance aligned to the right with two decimal places.
// Hint: Use composite formatting with alignment and precision to display the account balance.
// Test Data:
// Enter the account balance: 1050.75
// Expected Output:
// Account Balance: 1050.75
Console.WriteLine("Enter account balance: ");
decimal accountBalance = decimal.Parse(Console.ReadLine()); //remember to use decimal for money
Console.WriteLine("Account balance: {0,0:F2}", accountBalance); // F2 fixed point format with 2 decimal places




// Part 11

// You're building a movie ticket booking system and need to present the ticket price.
// Write a C# program that calculates and formats the ticket price with discounts.
// Prompt the user to enter the ticket price and discount percentage.
// Then, calculate the discounted price and display it aligned to the right with two decimal places.
// Hint: Use composite formatting with alignment and precision to display the discounted price.
// Test Data:
// Enter the ticket price: 25.50
// Enter the discount percentage: 15
// Expected Output:
// Discounted Price: 21.68
Console.WriteLine("Enter the ticket price: ");
decimal ticketPrice = decimal.Parse(Console.ReadLine());
Console.WriteLine("Enter the discount percentage: ");
decimal discountPercent = decimal.Parse(Console.ReadLine());
decimal discountedPrice = ticketPrice - (ticketPrice * discountPercent/100);
Console.WriteLine("Discounted Price: {0,1:F2}", discountedPrice);




// Part 12

// Picture yourself developing a gaming platform and need to display the player's score.
// Create a C# program that formats and displays the player's score.
// Prompt the user to enter the player's score.
// Then, display the score aligned to the right with a width of 8 characters.
// Hint: Use composite formatting with alignment to display the player's score.
// Test Data:
// Enter the player's score: 10325
// Expected Output:
// Player's Score:   10325
Console.WriteLine("Enter the player's score: ");
int playerScore = int.Parse(Console.ReadLine());
Console.WriteLine("Player's Score: {0, 8}", playerScore);




// Part 13

// You're working on a data analysis tool and need to present the statistical results.
// Develop a C# program that formats and displays the average value of a dataset.
// Prompt the user to enter a series of numbers separated by spaces.
// Then, calculate the average value and display it aligned to the right with two decimal places.
// Hint: Use composite formatting with alignment and precision to display the average value.
// Test Data:
// Enter a series of numbers: 10 15 20 25 30
// Expected Output:
// Average Value: 20.00
Console.WriteLine("Enter a series of numbers: ");
string numbersSet = Console.ReadLine();
string[] numbers = numbersSet.Split(' ');
int sum = 0;
foreach (var numberMem in numbers)
{
    sum += int.Parse(numberMem);
}
double average = (double)sum / numbers.Length;
Console.WriteLine("Average Value: {0,1:F2}", average);




// Part 14

// Imagine you're designing a weather app and need to show the temperature forecast.
// Write a C# program that calculates and formats the average temperature.
// Prompt the user to enter the temperatures for three days separated by spaces.
// Then, calculate the average temperature and display it aligned to the right with one decimal place.
// Hint: Use composite formatting with alignment and precision to display the average temperature.
// Test Data:
// Enter temperatures for 3 days: 25.5 28.7 22.3
// Expected Output:
// Average Temperature: 25.5
Console.WriteLine("Enter temperatures for 3 days: ");
string tempsSet = Console.ReadLine();
string[] temps = tempsSet.Split(' ');
decimal tempSum = 0;
foreach (var temp in temps)
{
    tempSum += decimal.Parse(temp);
}
decimal tempAverage = tempSum / temps.Length;
Console.WriteLine("Average Temperature: {0,1:F1}", tempAverage);



// Part 15

// You're building a fitness tracker and need to present the daily step count.
// Create a C# program that formats and displays the total steps for a day.
// Prompt the user to enter the steps taken.
// Then, display the step count aligned to the right with a width of 6 characters.
// Hint: Use composite formatting with alignment to display the step count.
// Test Data:
// Enter the steps taken: 12345
// Expected Output:
// Step Count:  12345
Console.WriteLine("Enter the steps taken: ");
int steps = int.Parse(Console.ReadLine());
Console.WriteLine("Step Count: {0,6}", steps);




