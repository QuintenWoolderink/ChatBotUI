Find the API Keys section
Click Create new secret key.
Give it a name/project.
Copy the key somewhere safe.

install these packages via NuGet Package Manager:
```console
dotnet add package dotenv.net
dotnet add package OpenAI
```

Add the key to an .env file in the root of your project and put this in front of it: OpenAI_API_Key=

executing works best in the terminal do:
dotnet run

you can change the model you want to use in the code from file Form1.cs at line 41
change gpt-5-nano with your desired model.
