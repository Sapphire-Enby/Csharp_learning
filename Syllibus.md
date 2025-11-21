# C# Learning Path - Assignments & Labs Outline

A structured progression from fundamentals to practical projects for learning C#.

---

## Phase 1: C# Fundamentals (Weeks 1-2)

**Assignment 1.1: Hello World & Basic Syntax**
- Create a console app that takes user input and performs string operations
- Practice: variables, data types, string interpolation, basic I/O

- **Assignment 1.2: Control Flow Challenge**
- Build a simple number guessing game (if/else, loops, random numbers)
- Add difficulty levels and score tracking

**Assignment 1.3: Collections & Methods**
- Create a to-do list manager using Lists
- Methods for add, remove, display, search
- Practice LINQ basics (Where, Select, OrderBy)

---

## Phase 2: Object-Oriented Programming (Weeks 3-4)

**Lab 2.1: Class Design**
- Build a character creation system (RPG-style)
- Properties, constructors, methods
- Practice encapsulation (public/private)

**Lab 2.2: Inheritance & Polymorphism**
- Extend Lab 2.1: Create class hierarchy (Warrior, Mage, Rogue inherit from Character)
- Override methods (Attack(), Defend())
- Implement interfaces (IHealable, IBuffable)

**Assignment 2.3: Mini Project - Inventory System**
- Item classes with inheritance (Weapon, Armor, Potion)
- Character inventory management
- Use polymorphism for item effects

---

## Phase 3: File I/O & Error Handling (Week 5)

**Lab 3.1: Data Persistence**
- Save/load character data to JSON files
- Practice using `System.Text.Json` or `Newtonsoft.Json`
- Implement try-catch for file operations

**Assignment 3.2: Log Parser**
- Read a log file and extract specific information
- Generate summary report
- Handle missing files and corrupt data gracefully

---

## Phase 4: Collections & LINQ Mastery (Week 6)

**Lab 4.1: Data Processing**
- Work with CSV data (parse, filter, transform)
- Use LINQ for complex queries
- Dictionaries for lookups and grouping

**Assignment 4.2: Contact Manager**
- Store contacts with multiple fields
- Search/filter functionality using LINQ
- Sort by different criteria

---

## Phase 5: Practical Projects (Weeks 7-8)

**Project 5.1: Command-Line Tool**
Build a useful utility (pick one based on interest):
- File organizer (sort by type, date, size)
- Markdown to HTML converter
- Bulk file renamer with regex patterns

**Project 5.2: Text-Based Game**
- Multi-room adventure or roguelike
- Combat system, inventory, save/load
- Combines all previous concepts

---

## Phase 6: Intermediate Concepts (Weeks 9-10)

**Lab 6.1: Events & Delegates**
- Observer pattern implementation
- Event-driven combat system
- Custom event handlers

**Assignment 6.2: Async Programming**
- Build a web scraper or API consumer
- Use `async`/`await` for HTTP requests
- Handle multiple concurrent operations

**Lab 6.3: Generics**
- Create generic collection classes (Stack, Queue)
- Generic methods for type-safe operations
- Constraints and where clauses

---

## Phase 7: Real-World Application (Weeks 11-12)

**Final Project Options:**

### 1. Task Management CLI App
- Full CRUD operations
- Multiple projects/categories
- JSON persistence, search, filtering
- Due dates and priority levels

### 2. Simple REST API (using ASP.NET Core Minimal APIs)
- Book/movie collection API
- CRUD endpoints
- In-memory data or JSON file storage

### 3. Discord Bot (using Discord.NET)
- Respond to commands
- Store user data
- Fun utilities or game features

---

## Additional Practice Ideas Throughout

- **Daily Challenges**: LeetCode/HackerRank problems in C#
- **Code Review**: Refactor old assignments with new knowledge
- **Mini Katas**: Small 30-minute exercises (FizzBuzz variations, palindrome checkers, etc.)

---

## Notes

- Focus on console applications first - they're great for learning fundamentals
- Each phase builds on previous knowledge
- Adjust pace based on comfort level
- Consider specific areas (web dev, game dev, desktop apps) for later specialization