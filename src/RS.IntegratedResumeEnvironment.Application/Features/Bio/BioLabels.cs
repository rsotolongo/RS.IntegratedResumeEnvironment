using RS.IntegratedResumeEnvironment.Domain.Sources;

namespace RS.IntegratedResumeEnvironment.Application.Features.Bio;

internal sealed record BioLabels(
    string PersonalInformation,
    string Location,
    string WorkAuthorization,
    string Email,
    string Phone,
    string LinkedIn,
    string GitHub,
    string About,
    string Summary,
    string Experience,
    string ToolsUsed,
    string Education,
    string Certifications,
    string Projects,
    string Skills,
    string Publications,
    string Honors,
    string Courses,
    string Languages,
    string Organizations,
    string Interests,
    string Recommendations,
    string Present)
{
    private static readonly BioLabels English = new(
        "Personal Information",
        "Location",
        "Work authorization",
        "Email",
        "Phone",
        "LinkedIn",
        "GitHub",
        "About",
        "Summary",
        "Experience",
        "Tools and technologies used",
        "Education",
        "Certifications",
        "Projects",
        "Skills",
        "Publications",
        "Honors & Awards",
        "Courses",
        "Languages",
        "Organizations",
        "Interests",
        "Recommendations",
        "Present");

    private static readonly BioLabels Spanish = new(
        "Información personal",
        "Ubicación",
        "Autorización de trabajo",
        "Correo electrónico",
        "Teléfono",
        "LinkedIn",
        "GitHub",
        "Acerca de",
        "Resumen",
        "Experiencia",
        "Herramientas y tecnologías utilizadas",
        "Educación",
        "Certificaciones",
        "Proyectos",
        "Habilidades",
        "Publicaciones",
        "Honores y premios",
        "Cursos",
        "Idiomas",
        "Organizaciones",
        "Intereses",
        "Recomendaciones",
        "Actualidad");

    public static BioLabels For(Locale locale)
    {
        return locale is Locale.Es ? Spanish : English;
    }
}
