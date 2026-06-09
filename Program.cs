using FriendlyServerlessApi;
using FriendlyServerlessApi.eVoucher;
using FriendlyServerlessApi.LDAP;
using FriendlyServerlessApi.OLM;
//using FriendlyServerlessApi.LDAP;
using FriendlyServerlessApi.Repository.DbRepository;
using FriendlyServerlessApi.Repository.DbServices;
using FriendlyServerlessApi.SDP.Charge;
using FriendlyServerlessApi.SDP.SendSMS;
using FriendlyServerlessApi.Validation;
using Microsoft.EntityFrameworkCore;
using SoapCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddDbContext<ExpressDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.Configure<SoapCredentialsOptions>(
    builder.Configuration.GetSection("SoapCredentials"));

builder.Services.Configure<SoapLDAPCredentialsOptions>(
    builder.Configuration.GetSection("SoapLDAPCredentials"));

builder.Services.Configure<ReserveCommitCredentialsOptions>(
    builder.Configuration.GetSection("SoapCredentialsResCom"));

builder.Services.Configure<SmsOptions>(builder.Configuration.GetSection("Sms"));

builder.Services.AddScoped<SmsNotification, NotifySmsReceptionService>();
builder.Services.AddScoped<IDbRepository, DbRepository>();

builder.Services.AddScoped<DbService>();

builder.Services.AddScoped<Korisnik>();

builder.Services.AddScoped<Konekcija>();

builder.Services.AddScoped<ValidateRequest>();

builder.Services.AddScoped<HandleFailure>();

builder.Services.AddScoped<ResCommService>();

builder.Services.AddScoped<ReserveCommit>();
builder.Services.AddScoped<SendSms>();
builder.Services.AddScoped<SendSmsSDP>();
builder.Services.AddScoped<eVoucherService>();

var olmBaseUrl = builder.Configuration["OLMUrl"];
var eVoucherBaseUrl = builder.Configuration["eVoucherUrl"];

if (string.IsNullOrEmpty(olmBaseUrl))
{
    throw new InvalidOperationException("OLMUrl is not configured in the application settings.");
}

if (string.IsNullOrEmpty(eVoucherBaseUrl))
{
    throw new InvalidOperationException("eVoucherUrl is not configured in the application settings.");
}

builder.Services.AddScoped<Olm>(serviceProvider =>
{
    var httpClient = new HttpClient
    {
        BaseAddress = new Uri(olmBaseUrl)
    };
    return new Olm(httpClient, olmBaseUrl);
});

builder.Services.AddScoped<eVoucherRecharge>(serviceProvider =>
{
    var httpClient = new HttpClient
    {
        BaseAddress = new Uri(eVoucherBaseUrl)
    };
    return new eVoucherRecharge(httpClient, eVoucherBaseUrl);
});

// Add AWS Lambda support. When application is run in Lambda Kestrel is swapped out as the web server with Amazon.Lambda.AspNetCoreServer. This
// package will act as the webserver translating request and responses between the Lambda event source and ASP.NET Core.
builder.Services.AddAWSLambdaHosting(LambdaEventSource.RestApi);

var app = builder.Build();


app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/", () => "Welcome to running ASP.NET Core Minimal Friendly API on AWS Lambda");

app.Use(async (context, next) =>
{
    if (context.Request.Path.HasValue &&
        context.Request.Path.Value.Equals("/FriendlyDopuna.asmx", StringComparison.OrdinalIgnoreCase))
    {
        // Preusmeri bilo koju varijaciju na taèan case
        context.Request.Path = "/FriendlyDopuna.asmx";
    }
    await next();
});

SoapCore.SoapEndpointExtensions.UseSoapEndpoint<SmsNotification>(//<INotifySmsReceptionService>(
    (IApplicationBuilder)app,
    //"/Service.svc",
    "/FriendlyDopuna.asmx",
    new SoapEncoderOptions(),
    SoapSerializer.XmlSerializer
);

app.Run();
