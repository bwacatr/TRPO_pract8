using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRPO_pract8
{
    public class TrainingList
    {
        public ObservableCollection<TrainingSession> Sessions;

        

        public void AddSession(TrainingSession session) 
        {
            Sessions.Add(session);
        }

        public void EditSession(TrainingSession session, TrainingSession editedSession)
        {
            var currentSession = Sessions.Select(x => x == session) as TrainingSession;
            if (currentSession != null) 
            {
                currentSession = editedSession;
            }
        }

        public void RemoveSession(TrainingSession session) 
        {
            var currentSession = Sessions.Select(x => x == session) as TrainingSession;

            if (currentSession != null) 
            {
                Sessions.Remove(currentSession);
            }
        }
    }
}
