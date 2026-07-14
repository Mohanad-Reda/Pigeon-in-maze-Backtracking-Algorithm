# Pigeon in a Maze – Backtracking Visualizer

This is a visualization of a backtracking algorithm which was implemented using C#, the visualization shows a pigeon trying to find every possible path to the piece of bread and everytime it reaches a dead-end it goes back to the last possible path and tries to take a different path. This project was not a solo effort it was a team effort due to it being a group project for a university Algorimths course however I continued developing and refining it after the project submission by imporving the GUI and the logical side of the application.

---

## Features

- Interactive maze visualization
- Backtracking (Depth-First Search) algorithm
- Manual and automatic search modes
- Step-by-step execution
- Stores every unique successful path
- View any discovered solution
- Reset and replay functionality

---

## Controls

| Action | Control |
|---------|---------|
| Select pigeon | Left Mouse Click |
| Select bread | Left Mouse Click |
| Next Step | **Space** or **Next Step** button |
| Automatic Search | **Y** or **Start Auto** button |
| Reset | **R** or **Reset Maze** button |
| View Solution | Select a path and click **View Selected Path** |

---

## Algorithm

The application uses the **Backtracking (Depth-First Search)** algorithm.

Each possible move generates a new search state that stores:

- The current maze layout
- The pigeon position
- The path taken to reach that state

Valid states are pushed onto a stack and explored until every possible path has been visited. Whenever the bread is reached, the successful path is saved and added to the solution list.

---

## Technologies

- C#
- Windows Forms (.NET Framework)
- GDI+ Graphics
- Object-Oriented Programming

---

## How to Run

1. Open `Pigeon in a maze.sln` using Visual Studio.
2. Build and run the project.
3. Select the pigeon position.
4. Select the bread position.
5. Start the search using the controls.

---

## Author

**Mohanad Reda**

Computer Science Student – MSA University