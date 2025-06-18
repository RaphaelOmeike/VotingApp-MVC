using SurveyHustler.SharedKernel;

namespace SurveyHustler.Domain.Errors
{
    public static class DomainErrors
    {
        public static class Session
        {
            public static Error NameAlreadyInUse(string name) => Error.Problem(
                "Session.NameAlreadyInUse",
                $"The specified name {name} is already in use.");
            public static Error NotFound(Guid id) => Error.NotFound(
                "Session.NotFound",
                $"The session with the identifier {id} was not found.");
        }

        public static class School
        {
            public static Error NameAlreadyInUse(string name) => Error.Problem(
                "School.NameAlreadyInUse",
                $"The specified name {name} is already in use.");
            public static Error NotFound(Guid id) => Error.NotFound(
                "School.NotFound",
                $"The school with the identifier {id} was not found.");
        }
        //public static class EventStatus
        //{
        //    public static readonly Func<string, Error> NameAlreadyInUse = name => new(
        //        "EventStatus.NameAlreadyInUse",
        //        $"The specified name {name} is already in use.");
        //    public static readonly Func<Guid, Error> NotFound = id => new(
        //        "EventStatus.NotFound",
        //        $"The eventstatus with the identifier {id} was not found.");
        //}

        //public static class User
        //{
        //    public static readonly Error InvalidCredentials = new(
        //        "User.InvalidCredentials",
        //        $"The user entered invalid credentials.");
        //    //public static readonly Func<Guid, Error> NotFound = id => new(
        //    //    "Event.NotFound",
        //    //    $"The event with the identifier {id} was not found.");
        //}
    }
}
