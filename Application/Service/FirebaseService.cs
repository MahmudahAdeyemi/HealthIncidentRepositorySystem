using Application.Interfaces.Services;
using Domain.Enum;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Logging;

namespace Application.Service;

public class FirebaseService : IFirebaseService
{
    private readonly ILogger<FirebaseService> _logger;
    public FirebaseService(ILogger<FirebaseService> logger)
    {
        if (FirebaseApp.DefaultInstance == null)
        {
            FirebaseApp.Create(new AppOptions()
            {
                Credential = GoogleCredential.FromFile("/Users/mahmudah/Source/Repos/HealthIncidentReportingSystem/Application/Service/healthincidentreportingsystem-firebase-adminsdk-fbsvc-ca63019c44.json")
            });
        }
        _logger = logger;
    }

    public async Task SendNotification(string incidentId, string? rejectionReason,IncidentStatus status, string token)
    {
        var message = new Message()
        {
            Token = token,
            Data = new Dictionary<string, string>()
            {
                {"incidentId", incidentId},
                {"status", status.ToString()},
                {"rejectionReason", rejectionReason},
            }
        };
        try
        {
            string response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
            _logger.LogInformation(response);
        }
        catch (Exception e)
        {
            _logger.LogError(e.Message);
        }
        
        
        
    }
}