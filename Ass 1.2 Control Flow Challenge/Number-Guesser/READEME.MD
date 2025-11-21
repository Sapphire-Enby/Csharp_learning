# Challenge Instructions

```
- **Assignment 1.2: Control Flow Challenge**
- Build a simple number guessing game (if/else, loops, random numbers)
- Add difficulty levels and score tracking
```

## First Commit
    code is functioning, responds properly to non numerical nulls and white space console inputs
    seems to be tracking guesses properly, not ticking on an invalid guess. 
    code deaviated from psudo, needs updating
    
### TODO:
    Refactor? Rename? Both?
```csharp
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
```
    also could use refactoring, or maybe renaming of the helper methods?
    'PromptGuess' is very ambiguous for handling prompts, gathering input, 
    a lot of functions are writing directly to console, consider compartamentalizing the 
    console related commands to its down section awaiting calls for pre written prompts,
    this should improve readability

    Regardless anything handling console input: passes instring to a Validation check 

### TODO:
    - isolate console prompting and reading to its own methodology and replace conole commands with calls to new method
    
    - Prompt Guess or input Validation loop:
        input Validation loop:
            Call console handler to get new valid input:
                console can call prompt for guest to write prompt and read value
                    console itself or another method can have that value validated and type converted to int: -1 if fail 0-9 otherwise
                    if -1 we need to start input validation loop over, fail conditions result in recursive calls 
    it seems we can have promp Guess call a console funtion that returns an int, console will send console in to .TryParse and send value back, then just recursivly call another attempt (or change an outside sentinal for a do while loop)

    upon getting a valid entry:
        we can pass to an entry handler method:
            icrement attempts,