# README #

This README would normally document whatever steps are necessary to get your application up and running.

### What is this repository for? ###

* Quick summary: Selfcare App APIs. It exposes all the business and backend related functions on REST APIs to be consumed by the App or any other channel.
* Version
* [Learn Markdown](https://bitbucket.org/tutorials/markdowndemo)

### How do I get set up? ###

* Summary of set up : the project is deployed on SCAPI1 and SCAPI2, using IIS8.
* Configuration: each micro-service has its own configuration (App Settings). The shared configuration stored in VMWSC DB.
* Dependencies: EF6.0, WINSCP. Other references would be downloaded from Nuget on build.
* Database configuration: DB is not a multi-version micro-service compatabile. Therefore, all changes on the database should be Backward compatabile.
* How to run tests: On each build, each micro-service test cases need to be run successfully.
* Deployment instructions: N/A

### Contribution guidelines ###

* Writing tests
* Code review: Code review would be applied each two sprints. The set of changes would be reviewed in terms of code quality and sepeartion of concerns. 
* Other guidelines 

### Who do I talk to? ###

* Repo owner or admin ( LeadingPoint + Peter)
* Other community or team contact (Khamies, Eyad)