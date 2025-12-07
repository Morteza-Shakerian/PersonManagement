using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonManagement
{
    internal class PersonManager
    {
        private static int _lastId;
        static List<Person> persons;
        public PersonManager()
        {
            if (persons == null)
                persons = new List<Person>();
        }
        public void RemovePerson(Person person)
        {
            persons.Remove(person);
            RefreshId();
        }
        public void RefreshId()
        {
            _lastId = 0;
            foreach (var person in persons)
            {
                _lastId++;
                person.ID = _lastId;
            }
        }

        public IReadOnlyList<Person> GetPersons()
        {
            return persons;
        }

        public OperationResult AddPerson(Person person)
        {
            var validation = person.Validate();
            if (validation.IsSuccess)
            {
                _lastId++;
                person.ID = _lastId;
                persons.Add(person);
                return OperationResult.Success("شخص با موفقیت اضافه شد.");
            }
            return validation;
        }
    }
}
