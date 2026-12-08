<p align="center">
    <img src="https://github.com/user-attachments/assets/499ceb0d-f915-4779-84dd-335127a436a3" width="200" height="200" />
</p>

[![Build and Publish](https://github.com/kris701/ModelExtractor/actions/workflows/dotnet.yml/badge.svg)](https://github.com/kris701/ModelExtractor/actions/workflows/dotnet.yml)
![Nuget](https://img.shields.io/nuget/v/ModelExtractor)
![Nuget](https://img.shields.io/nuget/dt/ModelExtractor)
![GitHub last commit (branch)](https://img.shields.io/github/last-commit/kris701/ModelExtractor/main)
![GitHub commit activity (branch)](https://img.shields.io/github/commit-activity/m/kris701/ModelExtractor)
![Static Badge](https://img.shields.io/badge/Platform-Windows-blue)
![Static Badge](https://img.shields.io/badge/Platform-Linux-blue)
![Static Badge](https://img.shields.io/badge/Framework-dotnet--10.0-green)

# ModelExtractor

This is a small tool to "copy" models between C# projects, without having to include whatever transient references another project has.

Say you have this following `example.cs` file:
```csharp
namespace Something
{
	public class AuthenticationOutput
	{
		[SpecialProperty("OnlyWorks")]
		public UserModel User { get; set; }
		public bool ShouldChangePassword { get; set; }
		[JsonPropertyName("jwtToken")]
		public string JWTToken { get; set; }

		public AuthenticationOutput(UserModel user, bool shouldChangePassword, string jWTToken)
		{
			User = user;
			ShouldChangePassword = shouldChangePassword;
			JWTToken = jWTToken;
		}
	}
}
```
But you JUST want the data model itself, just use:

`modelextractor -t example.cs -p CSharpProducer`

It will output a generated CS file with the basic model:
```ts
// This document is auto generated!
public class AuthenticationOutput
{
	public UserModel User { get; set; }
	public bool ShouldChangePassword { get; set; }
	public string JWTToken { get; set; }
}
```

The currently available producers are:
* `CSharpProducer`, to make CS code

This package is available as a tool on the [NuGet Package Manager](https://www.nuget.org/packages/ModelExtractor/), so you can install it by writing `dotnet tool install ModelExtractor` in a terminal.