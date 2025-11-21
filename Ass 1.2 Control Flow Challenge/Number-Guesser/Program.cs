/*
    Number Guessing Game
    This is a simple console application where the user has to guess a randomly generated number.
    For the Start of the project, we will just start with a single digit number (0-9).

    Helper Methods:
    1. Generate Random Number: A method to generate a random number between 0 and 9.
    2. Validate Input: A method to validate if the user input is a digit between 0 and 9.
    3. Process Guess: A method to compare the user input with the generated number and provide feedback.

    Game Methods:
    1. Start Game: Initializes the game, generates the random number, and sets attempts to 0.
    2. Main Game Loop: Continuously prompts the user for input until they guess correctly or run out of attempts.
    3. Prompt Guess Input: Prompts the user to enter their guess and reads the input.
    4. End Game: Displays the result of the game (win/lose) and the correct number if the user loses.

    Process:

    Start Game Loop
    #init
        # Set Random Number and Attempts 
        Generate a random number between 0 and 9
        Initialize attempts to 0

    #Main Loop
        
        While attempts < 3  #Check Attempts_left
            # If so Prompt and read input
            Prompt user for input
            Read user input
            # Validate Input Integrity (0-9)
            # Error If invalid; else Process Guess

            If input is equal to random number
                Print "Congratulations! You've guessed the number!"
                Break loop
            Else
                Increment attempts
                Print "Incorrect guess. Try again."
        If attempts == 3
            Print "Sorry, you've used all your attempts. The correct number was [random number]."
    End Game Loop
*/

// Initalize the application
using System;


public class Program
{
    // random generator instance
    static Random randomGenerator = new Random();

    // game state variables
    private static int randomNumber;
    private static int attempts;
    private static int MaxAttempts;
    private static bool guessResult;

    // Helper Methods
    static void GenerateRandomNumber()
    {
        randomNumber = randomGenerator.Next(0, 10); // Generates a number between 0 and 9
        Console.WriteLine($"[Debug] Generated Number: {randomNumber}"); // Debug line to show the generated number
    }
    static void InitalizeGame()
    {
        // initializes the game state
        // generates random number and sets attempts and max attempts
        GenerateRandomNumber();
        attempts = 0;
        MaxAttempts = 3;
    }
        
    static bool ValidateInput(string userInputAttempt, out int guessDigit) // take a string and returns true or false if its a proper guess.  // if its a proper guess it'll return that as well increment attempts
    // as well as outputting the validly guessed digit
    {
        guessDigit = -1;    // default value, will be set if valid input
        if (userInputAttempt.Length==1 && int.TryParse(userInputAttempt, out guessDigit) && guessDigit >=0 && guessDigit <=9 ){
            attempts++;
            return true;
        } 
        else{
            Console.WriteLine("Invalid input. Please enter a single digit between 0 and 9.");  
            return false;
        }
    }

    static bool ProcessGuessValue(int inNum){
    // compares user input to random number and returns true if they match
    // also prints feedback to user
        bool result= (inNum==randomNumber);
        Console.WriteLine($"You guessed: {attempts} time(s).");
        if(result)
            Console.WriteLine("Correct Guess");
        else
            Console.WriteLine("Wrong Guess");       
        return result;
    }

    static bool PromptGuess(out bool guestResult)
    /*
        Prompts the user for input
        makes variable to hold current guess
        loops until ValidateInput call is true (valid input)
            then calls ProcessGuess with valid input
                which returns guess==randomNumber
        
        always returns guess==randomNumber
    */
    {
        // prompt user for input 
        Console.WriteLine("Please enter your guess (0-9): ");
        string? userInputAttempt = Console.ReadLine();
        
        // variable to hold current guess
        // loop until ValidateInput call is true (valid input)
        if(ValidateInput(userInputAttempt ?? string.Empty, out int guessDigit)){
            guestResult= ProcessGuessValue(guessDigit);
            return guestResult;
        }
        else
            return PromptGuess(out guestResult);
        
    }

    static void endgame()   // displays end game message based on win/loss
    {
        if(guessResult){
            Console.WriteLine("Congratulations! You've guessed the number!");
            return;
        }
        else{
            Console.WriteLine($"Sorry, you've used all your attempts. The correct number was {randomNumber}.");
            return;
        }
    }
    static void gameloop() // recursive game loop
    {
        PromptGuess(out guessResult); // prompt user for input and process guess
        
        if (guessResult || attempts>=MaxAttempts)// end game if guessed correctly or max attempts reached
            endgame(); 
        else 
            gameloop();// otherwise continue game loop
        
        
    }

    // Main method to start the application
    static void Main()
    {
        InitalizeGame();
        gameloop(); 
        
    }
};