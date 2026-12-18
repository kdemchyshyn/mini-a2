# Design

## Starting point

https://github.com/kdemchyshyn/mini-a1.git
commit: ad41c61fd08c9c5f6662961926a52e6de5a2a7f8

## Structure

The diagram (file name) and a short description: projects and layers, what each is responsible for, and which way the
dependencies go. Mark what changed compared with Mini Assignment 1.

[Architecture diagram](./docs-diagram.mmd)

Changes: now we divide our solution on 3 projects Presenter, Model and View. ...

## MVC or MVP
I choose the MVP. First of all - my design of mini 1 allows to easily modify it to the MVP.
Main reason why I choose it, to be able to add different views implementations (Console or GUI) without rewriting when and what to show - only how to show it. Another reason, it gives more testability for the project.

All the classes are in their particular projects so it is obvious which are part of which. 
GUI and console is just different way to react on the system changes. Presenter tells them what to show - they show it.

## Achievements

How the achievements learn what happens in the game without the game knowing about them. Where their progress lives,
how it survives a save and load, and how unlocked achievements survive a restart. What it takes to add a fourth one.

## Patterns

Copy this section for every pattern you use.

### Pattern: name

- **Problem:** what goes wrong without it in this game.
- **Main idea:**
- **How it is implemented here:** classes and files.
- **Limitations and risks:**
- 
### Pattern: MVP

- **Problem:** Adding different visuals are hard and needs to rewrite whole application loop.
- **Main idea:** divide classes on 3 parts - model (isolated, business logic only), presenter(what to show and when, also gives commands to model), view (shows data to user and gets input to the presenter)
- **How it is implemented here:** 
- **Limitations and risks:**

## Decisions on ambiguous requirements

Each decision and the reason for it.

## AI usage

Which tools you used, for what, and where the histories are.
