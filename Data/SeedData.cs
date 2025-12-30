using SecurityDashboard.Api.Models;

namespace SecurityDashboard.Api.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext context)
        {
            if (!context.Vulnerabilities.Any())
            {
                context.Vulnerabilities.AddRange(
                    new Vulnerability { VulnerabilityId = "VULN-001", Title = "SQL Injection", Severity = "Critical", Asset = "Customer Portal", Status = "Open", LastSeen = DateTime.UtcNow.AddDays(-1) },
                    new Vulnerability { VulnerabilityId = "VULN-002", Title = "Cross-Site Scripting", Severity = "High", Asset = "Admin UI", Status = "In Progress", LastSeen = DateTime.UtcNow.AddDays(-2) },
                    new Vulnerability { VulnerabilityId = "VULN-003", Title = "Open Redirect", Severity = "Medium", Asset = "Login Page", Status = "Closed", LastSeen = DateTime.UtcNow.AddDays(-5) },
                    new Vulnerability { VulnerabilityId = "VULN-004", Title = "Insecure Direct Object Reference", Severity = "Critical", Asset = "Payment Gateway", Status = "Open", LastSeen = DateTime.UtcNow.AddDays(-1) },
                    new Vulnerability { VulnerabilityId = "VULN-005", Title = "Broken Authentication", Severity = "High", Asset = "User Profile", Status = "In Progress", LastSeen = DateTime.UtcNow.AddDays(-3) },
                    new Vulnerability { VulnerabilityId = "VULN-006", Title = "Sensitive Data Exposure", Severity = "Medium", Asset = "Database Server", Status = "Open", LastSeen = DateTime.UtcNow.AddDays(-7) },
                    new Vulnerability { VulnerabilityId = "VULN-007", Title = "Security Misconfiguration", Severity = "Low", Asset = "Web Server", Status = "Open", LastSeen = DateTime.UtcNow.AddDays(-10) },
                    new Vulnerability { VulnerabilityId = "VULN-008", Title = "Directory Traversal", Severity = "High", Asset = "File Server", Status = "Closed", LastSeen = DateTime.UtcNow.AddDays(-4) },
                    new Vulnerability { VulnerabilityId = "VULN-009", Title = "CSRF", Severity = "Medium", Asset = "Admin UI", Status = "In Progress", LastSeen = DateTime.UtcNow.AddDays(-6) },
                    new Vulnerability { VulnerabilityId = "VULN-010", Title = "Unvalidated Redirects", Severity = "Low", Asset = "Login Page", Status = "Open", LastSeen = DateTime.UtcNow.AddDays(-8) },
                    new Vulnerability { VulnerabilityId = "VULN-011", Title = "Weak Password Policy", Severity = "High", Asset = "Authentication Service", Status = "Open", LastSeen = DateTime.UtcNow.AddDays(-2) },
                    new Vulnerability { VulnerabilityId = "VULN-012", Title = "Exposed Debug Endpoints", Severity = "Medium", Asset = "API Gateway", Status = "In Progress", LastSeen = DateTime.UtcNow.AddDays(-3) },
                    new Vulnerability { VulnerabilityId = "VULN-013", Title = "Improper Input Validation", Severity = "Critical", Asset = "Customer Portal", Status = "Open", LastSeen = DateTime.UtcNow.AddDays(-1) },
                    new Vulnerability { VulnerabilityId = "VULN-014", Title = "Information Disclosure", Severity = "Low", Asset = "Database Server", Status = "Closed", LastSeen = DateTime.UtcNow.AddDays(-5) },
                    new Vulnerability { VulnerabilityId = "VULN-015", Title = "Unpatched Software", Severity = "High", Asset = "Web Server", Status = "Open", LastSeen = DateTime.UtcNow.AddDays(-7) },
                    new Vulnerability { VulnerabilityId = "VULN-016", Title = "Default Credentials", Severity = "Critical", Asset = "Admin UI", Status = "Open", LastSeen = DateTime.UtcNow.AddDays(-2) },
                    new Vulnerability { VulnerabilityId = "VULN-017", Title = "Buffer Overflow", Severity = "High", Asset = "Payment Gateway", Status = "In Progress", LastSeen = DateTime.UtcNow.AddDays(-4) },
                    new Vulnerability { VulnerabilityId = "VULN-018", Title = "Directory Listing Enabled", Severity = "Medium", Asset = "File Server", Status = "Open", LastSeen = DateTime.UtcNow.AddDays(-6) },
                    new Vulnerability { VulnerabilityId = "VULN-019", Title = "Broken Access Control", Severity = "Critical", Asset = "Customer Portal", Status = "Open", LastSeen = DateTime.UtcNow.AddDays(-1) },
                    new Vulnerability { VulnerabilityId = "VULN-020", Title = "XML External Entity (XXE)", Severity = "High", Asset = "API Gateway", Status = "Closed", LastSeen = DateTime.UtcNow.AddDays(-3) }
                );

                context.SaveChanges();
            }
        }
    }
}
