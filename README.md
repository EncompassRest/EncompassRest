![GitHub last commit (master)](https://img.shields.io/github/last-commit/EncompassRest/EncompassRest/master.svg?logo=github&logoColor=lightgray&style=popout-square)
[![NuGet Version](https://img.shields.io/nuget/v/EncompassRest.svg?style=popout-square&logoColor=lightgray&logo=nuget)](https://www.nuget.org/packages/EncompassRest/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/EncompassRest.svg?style=popout-square&logoColor=lightgray&logo=nuget)](https://www.nuget.org/packages/EncompassRest/)
[![Build status](https://img.shields.io/azure-devops/build/tydude4christ/Public/1.svg?style=popout-square&logoColor=lightgray&logo=azuredevops)](https://dev.azure.com/tydude4christ/Public/_build?definitionId=1)

# EncompassRest
Encompass API Client Library for .NET.

## Supported frameworks

| Target | Supported runtimes |
| --- | --- |
| `net10.0` | .NET 10 |
| `net8.0` | .NET 8 |
| `netstandard2.1` | .NET Core 3.0+, .NET 5+ |
| `netstandard2.0` | .NET Framework 4.6.1+ and .NET Core 2.0+ |

`net45`, `net46`, and `netstandard1.1` are not supported. .NET Framework applications on 4.6.1 or later use the `netstandard2.0` build.

## Why does this exist?
You may wonder why this library exists when Ellie Mae has provided their own [Encompass API .NET Language Bindings](https://github.com/EllieMae/developerconnect-dotnet-bindings).

First, the Encompass API .NET Language Bindings were released long after the API's became available so users needed a common .NET library for consuming the Encompass API's, hence this library was born.

Second, the swagger generated Encompass API .NET Language Bindings are less robust compared to the custom crafted, well thought-out, and thoroughly tested EncompassRest library.

### More features
* Field ID support
* Dirty checking serialization to only send back the updated data
* Option to auto retrieve new token and resend the request when using an expired token
* Option to auto resend the request on server timeouts
* Raw API calls support
* Ability to assign and retrieve string properties as enum values to reduce the need of magic strings
* .NET Standard support
* Extension data support, for when Ellie Mae adds properties to the returned json objects but the library isn't updated yet
* `CancellationToken` support
* Properties are lazily created upon gets so you don't need to new them up first to use them
* `INotifyPropertyChanged` support
* Uses `decimal` instead of `double` to prevent precision loss

### Simpler
* More convenient interface with a single defined entry point, the `EncompassRestClient` object which is the equivalent of the `Session` object in the SDK
* Simpler Type names, e.g. `UCDDetail` instead of `LoanContractClosingCostClosingDisclosure3UCDDetails`
* Single NuGet package
* No configuration files
* Publicly exposes only relevant .NET API

### Optimized for performance
* Serializes directly to output `Stream` meaning no string allocation
* Reuses one `JsonSerializer` instance so it's cache isn't needed to be repopulated on each request
* `HttpClient` is in general more performant over `RestSharp`

## Getting started
1. Install the [EncompassRest](https://www.nuget.org/packages/EncompassRest) Nuget package.
2. [Create an async method](#create-an-async-method) in your consuming code.
3. [Create an `EncompassRestClient` object](#create-an-encompassrestclient-object).
4. [Use `EncompassRestClient` object](#use-encompassrestclient-object) to make API calls.

### Create an async method
EncompassRest is a fully asynchronous library meaning all of it's Encompass API calls are made asynchronously to allow great performance for maximum throughput. To get started using the library you need to create an `async` method. To avoid deadlocks with async code it is recommended you **_DO NOT_** use `Task.Result` or the `Task.Wait` methods and instead implement `async` all the way from the top, e.g. `Main` or your `Controller`s actions.

#### Web apps:
```c#
public async Task<IActionResult> GetAsync()
{
    // Your async code goes here
}
```

#### Console apps:
For C#7.1 and up you should use an async `Main` method like so.

```c#
public async Task Main()
{
    // Your async code goes here
}
```

For C#7 and below you should use `Task.Run` inside of `Main` to use async methods.

```c#
public void Main()
{
    Task.Run(async () => {
        // Your async code goes here
    }).GetAwaiter().GetResult();
}
```

### Create an `EncompassRestClient` object
The `EncompassRestClient` class implements `IDisposable` so it is recommended to use a `using` statement to automatically dispose of the object.

#### From user credentials which auto-retrieves new token when expired
```c#
using (var client = await EncompassRestClient.CreateAsync(
    new ClientParameters("apiClientId", "apiClientSecret"),
    tokenCreator => tokenCreator.FromUserCredentialsAsync("encompassInstanceId", "encompassUserId", "encompassPassword")))
{
    // use client
}
```

#### From authorization code
```c#
using (var client = await EncompassRestClient.CreateFromAuthorizationCodeAsync(
    new ClientParameters("apiClientId", "apiClientSecret"), "redirectUri", "authorizationCode"))
{
    // use client
}
```

#### From ISV client credentials
Partner integrations use the client-credentials grant. The token request is `POST https://api.elliemae.com/oauth2/v1/token` with HTTP Basic authentication and form fields `grant_type=client_credentials`, `instance_id`, and `scope=lp`. There is no refresh token. A 401 acquires a new token with the same grant. ICE documents the access token as active for 30 minutes, up to 24 hours, and it must be used at least once within 15 minutes. See [Authorization](https://developer.icemortgagetechnology.com/developer-connect/docs/authentication). Lenders continue to use the password grant.

```c#
using (var client = await EncompassRestClient.CreateFromClientCredentialsAsync(
    new ClientParameters("apiClientId", "apiClientSecret"), "BE1111234"))
{
    // use client
}
```

#### From access token
```c#
using (var client = await EncompassRestClient.CreateFromAccessTokenAsync(
    new ClientParameters("apiClientId", "apiClientSecret"), "accessToken"))
{
    // use client
}
```

### Use `EncompassRestClient` object
Use the various properties on `EncompassRestClient` such as `Loans`, `LoansV3`, `Schema`, `Webhook`, `Pipeline`, and `BatchUpdate` to make Encompass API calls. New integrations should prefer `LoansV3` and the other V3 routes. V1 routes that ICE has deprecated stay available and are marked obsolete.

### Dependency injection
Register the client with `Microsoft.Extensions.DependencyInjection`. The extension configures options, a named `IHttpClientFactory` client (`EncompassRest`), a separate token client (`EncompassRest.Token`), and `ILogger` through the HTTP pipeline. Resolving `IEncompassRestClient` does not block and does not call Encompass. `GetClientAsync`, or the first API call, retrieves the access token. Do not use `Task.Result` or `Task.Wait`.

The handler refreshes a 401 once, and concurrent 401s share that refresh. Gateway timeouts are retried only for idempotent methods (GET, HEAD, OPTIONS, PUT, DELETE, TRACE). POST and PATCH are not retried after a timeout. Logs include the method, path, and status code, and omit the query string, token, and body. The registered client is a singleton; application code should not dispose it. Attachment bytes are sent with a separate named client, `EncompassRest.Upload`, which does not add the Encompass bearer token.

```c#
services.AddEncompassRest(configuration.GetSection("EncompassRest"));
```

`AddEncompassRest` also accepts `IConfiguration` (section name `EncompassRest`) or a configuration delegate:

```c#
services.AddEncompassRest(options =>
{
    options.ApiClientId = "apiClientId";
    options.ApiClientSecret = "apiClientSecret";
    options.InstanceId = "BE11111111";
    options.UserId = "user";
    options.Password = "password";
    // ISV partner, no user password:
    // options.AuthenticationFlow = EncompassAuthenticationFlow.ClientCredentials;
    // options.ClientCredentialsScope = "lp";
});

public class LoanController
{
    private readonly IEncompassRestClientProvider _clientProvider;

    public LoanController(IEncompassRestClientProvider clientProvider) => _clientProvider = clientProvider;

    public async Task<string> GetRawLoanAsync(string loanId)
    {
        var client = await _clientProvider.GetClientAsync();
        return await client.LoansV3.GetLoanRawAsync(loanId);
    }
}
```

```json
{
  "EncompassRest": {
    "ApiClientId": "apiClientId",
    "ApiClientSecret": "apiClientSecret",
    "InstanceId": "BE11111111",
    "UserId": "user",
    "Password": "password",
    "BaseAddress": "https://api.elliemae.com/",
    "Timeout": "00:01:40",
    "TimeoutRetryCount": 1
  }
}
```

The returned `IHttpClientBuilder` is the API client, so additional handlers can be added after `AddEncompassRest`. The client keeps that `HttpClient` for its lifetime and recycles connections on .NET 8+ through `SocketsHttpHandler.PooledConnectionLifetime`.

---

## Resources
* [Developer Connect](https://docs.developer.elliemae.com/reference) - Encompass API's reference location.

* If you'd like to join our Slack channel please reach out to one of the repo's maintainers.

If you're interested in contributing please look over the [Guidelines Doc](Guidelines.md).
