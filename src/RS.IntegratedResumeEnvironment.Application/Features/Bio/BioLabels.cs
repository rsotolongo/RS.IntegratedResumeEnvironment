using RS.IntegratedResumeEnvironment.Domain.Sources;

namespace RS.IntegratedResumeEnvironment.Application.Features.Bio;

internal sealed record BioLabels(
    string Contact,
    string About,
    string Experience,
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
        "Contact",
        "About",
        "Experience",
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
        "Contacto",
        "Acerca de",
        "Experiencia",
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
