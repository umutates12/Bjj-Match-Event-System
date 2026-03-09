BJJ Match Event System
This is a simple C# project about a BJJ (Brazilian Jiu-Jitsu) match. It shows how to use Delegates and Events.
What this project does:
Events: When the match time is 0, the system sends a message to everyone. 
Subscribers: The Coach, Students, and Scoreboard "listen" to the event and give a reaction. Encapsulation: I used add and remove to manage who is listening to the match. 
How to use:When you run the program, it checks if the match type is "nogi" and if the time is 0. If these are true, it triggers the event and prints the messages to the console. 
