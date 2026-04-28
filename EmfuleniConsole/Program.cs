using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmfuleniMunicipality
{
    class Program
    {
        static void Main(string[] args)
        {
            // Welcome banner: informs the operator what this console application does.
            Console.WriteLine("=== Welcome to Emfuleni Municipality Service Desk ===");

            // 1. Register Residents
            // Ask the operator how many residents will be entered and parse the input.
            // Note: This code assumes valid numeric input; input validation could be
            // added later if needed to improve robustness.
            Console.Write("How many residents do you want to register? ");
            int numResidents = int.Parse(Console.ReadLine());

            // Create an in-memory list to keep all resident records entered during this session.
            List<Resident> residentsList = new List<Resident>();

            // Loop through the number of residents and collect basic information for each one.
            for (int i = 1; i <= numResidents; i++)
            {
                // Visual separator for readability when multiple residents are entered.
                Console.WriteLine($"\n--- Resident {i} ---");

                // Instantiate a new Resident object to populate.
                Resident newResident = new Resident();

                // Name: the resident's full name used for identification in reports.
                Console.Write("Name: ");
                newResident.Name = Console.ReadLine();

                // Address: used for locating incidents and recording service history.
                Console.Write("Address: ");
                newResident.Address = Console.ReadLine();

                // Account Number: a unique identifier for billing and account lookup.
                Console.Write("Account Number: ");
                newResident.AccountNumber = Console.ReadLine();

                // MonthlyUtilityUsage: numeric estimate of typical consumption.
                // This value may be used by managers to compute household impact.
                Console.Write("Monthly Utility Usage (kWh or litres): ");
                newResident.MonthlyUtilityUsage = double.Parse(Console.ReadLine());

                // Add the populated resident record to the list for later reference.
                residentsList.Add(newResident);
            }

            // 2. Log Service Requests
            // Ask how many service requests will be logged during this session.
            Console.Write("\nHow many service requests do you want to log? ");
            int numRequests = int.Parse(Console.ReadLine());

            // List to keep track of all requests so we can summarize them at the end.
            List<ServiceRequest> requestQueue = new List<ServiceRequest>();

            // UtilitiesManager encapsulates the business logic for processing requests
            // (priority calculation, resolution estimation adjustments, reporting, etc.).
            UtilitiesManager manager = new UtilitiesManager();

            // Loop to collect details for each service request.
            for (int i = 1; i <= numRequests; i++)
            {
                Console.WriteLine($"\n--- Service Request {i} ---");

                // Prompt the operator to select which resident this request belongs to by index.
                // We subtract 1 from the provided number to convert to zero-based list indexing.
                Console.Write($"Select resident by number (1 to {residentsList.Count}): ");
                int resIndex = int.Parse(Console.ReadLine()) - 1;

                // Instantiate a new ServiceRequest and associate it with the chosen resident.
                ServiceRequest req = new ServiceRequest();
                req.AssignedResident = residentsList[resIndex];

                // Collect the request type (human-readable description of the problem).
                Console.Write("Request Type (e.g., Water Outage, Burst Pipe): ");
                req.RequestType = Console.ReadLine();

                // Priority Level: operator-provided urgency rating on a 1-5 scale.
                Console.Write("Priority Level (1-5): ");
                req.PriorityLevel = int.Parse(Console.ReadLine());

                // Severity Level: more granular severity on a 1-10 scale used in calculations.
                Console.Write("Severity Level (1-10): ");
                req.SeverityLevel = int.Parse(Console.ReadLine());

                // EstimatedResolutionHours: initial estimate provided by the operator.
                Console.Write("Estimated Resolution Hours: ");
                req.EstimatedResolutionHours = int.Parse(Console.ReadLine());

                // 3 & 4. Process and Generate Report interactively
                // Call into the UtilitiesManager to compute derived metrics such as
                // UrgencyScore, AdjustedResolution and HouseholdImpactScore. Then
                // generate a report for the operator to review.
                manager.ProcessRequest(req);

                // Keep a copy of the processed request for final summary generation.
                requestQueue.Add(req);

                // Generate a single-request report (e.g., print details, suggested actions).
                manager.GenerateReport(req);
            }

            // 5 & 6. Final Summary Generation
            // After all requests have been entered and processed, print a final summary
            // highlighting the highest priority item for operational attention.
            Console.WriteLine("\n==== FINAL MUNICIPAL SUMMARY ====");
            if (requestQueue.Count > 0)
            {
                // Find the request with the highest urgency score so supervisors can act.
                ServiceRequest highestPriority = requestQueue.OrderByDescending(r => r.UrgencyScore).First();

                // Print the key information about the most urgent request.
                Console.WriteLine("Highest priority issue:");
                Console.WriteLine($"Resident: {highestPriority.AssignedResident.Name}");
                Console.WriteLine($"Service Type: {highestPriority.RequestType}");
                Console.WriteLine($"Urgency Score: {highestPriority.UrgencyScore}");
                Console.WriteLine($"Adjusted Resolution: {highestPriority.AdjustedResolution} hours");
                Console.WriteLine($"Household Impact Score: {highestPriority.HouseholdImpactScore:F2}");
            }

            // Farewell message and pause so the operator can read the final output.
            Console.WriteLine("\nThank you for using the Emfuleni Municipality Service Desk.");
            Console.ReadKey();
        }
    }
}