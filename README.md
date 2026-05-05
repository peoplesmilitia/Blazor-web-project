[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/DGxXkzp9)
# SDEV2301 Group Project – Starter Repository

Welcome to the **SDEV2301 Group Project starter repository**.

This repository provides a **basic starting structure** for your team’s project.

⚠️ **Important:**  
This README is **not the full project specification**.

The **official project instructions, requirements, and grading rubric are posted on Brightspace**.  
You must read the Brightspace specification to understand the complete expectations for this project.

---

## Team Information

Complete this section during your **first commit**.  
Fill in your team name and team members, then delete this instruction.

Team Name: Group 1 (Cluster 1)

Team Members:
- Esam (Position Services)
- Aviral (Employee Services)
- Ameer (Program Services)
- Josef (School Services)
  
## Where to Find the Full Project Specification

The complete project instructions are available on:

**Brightspace → SDEV2301 → Assesments → Assignments → Group Project – Full Web Application (Module 3)**

The Brightspace specification includes:

- project requirements
- functional expectations
- page requirements
- architecture requirements
- submission instructions
- grading rubric

If there is any difference between information in this repository and the Brightspace specification, **the Brightspace specification takes precedence**.

---

## Purpose of This Repository

This repository provides a shared GitHub repository for your team to collaborate on the group project.

Your team will create the Visual Studio solution and projects described in the Brightspace project specification and commit them to this repository.

---

## Expected Project Architecture

Your team should create a solution structure similar to the following.

Replace **TeamName** with your team name or team number.

Example:

```
TeamNameProjectSolution
│
├─ TeamNameProjectSystem (Class Library)
│   ├─ Entities
│   ├─ DAL
│   └─ BLL
│
└─ TeamName.BlazorApp
```

Example team names:

```
Team1ProjectSolution
TeamRedProjectSolution
TeamAlphaProjectSolution
```

This helps instructors easily identify which solution belongs to which team when reviewing code.

Your team repository should contain **one shared solution** used by all team members.
Do not create separate solutions for each student.

The **Blazor application should not access the DbContext directly**.  
All database access should go through the **BLL and DAL layers**.

---

## Team Collaboration Expectations

This is a **team project**. Your team must collaborate using Git.

Expected practices:

- commit changes regularly
- write meaningful commit messages
- avoid large "final commit" submissions
- ensure each team member contributes

Your instructors may review Git activity during the project.

---

## Project Milestones

The project will be completed over several guided work sessions.

Typical milestones include:

1. Project setup and architecture
2. Data pipeline (UI → BLL → DAL → Database)
3. First working CRUD page
4. Query and interactive pages
5. Integration and polish
6. Project demo and submission

Refer to **Brightspace** for the detailed milestone expectations.

---

## Getting Started

1. Clone your team repository.
2. Confirm the solution builds successfully.
3. Review the **full project specification on Brightspace**.
4. Meet with your team and assign responsibilities.
5. Begin the **project setup milestone**.

---

### Creating the Solution

When creating your Visual Studio solution, make sure the **Location** is inside the cloned repository folder (for example the `src` folder).

Do NOT create the solution in the default `C:\Users\username\source\repos` location.

### Visual Studio Solution Setting

When creating the solution, make sure the option **"Place solution and project in the same directory"** is **unchecked**.

This prevents Visual Studio from creating unnecessary nested folders.

### Important Setup Rule

Your team must work from **this shared repository only**.

Every team member should clone this repository and contribute to the same solution.  
Do NOT create separate repositories or separate projects for individual students.

---

## Questions

If anything is unclear:

- review the **Brightspace project specification**
- ask your instructor during class
- discuss with your project team

---

Good luck and build something great!
