using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace _13__Quests
{
    class Quest
    {
        // Private properties
        private string name;
        private string requiredItem;
        private int requiredAmount;
        private bool complete;
        private int remainingAmount;
        private Item questItem;


        // Public Properties
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string RequiredItem
        {
            get { return requiredItem; }
            set { requiredItem = value; }
        }

        public int RequiredAmount
        {
            get { return requiredAmount; }
            set { requiredAmount = value; }
        }

        public bool Complete
        {
            get { return RemainingAmount <= 0 ? true : false; }
            set { complete = value; }
        }

        public int RemainingAmount
        {
            get { return (requiredAmount - questItem.Amount) < 0 ? 0 : (requiredAmount - questItem.Amount); }
            set { remainingAmount = value; }
        }

        public Item QuestItem
        {
            get { return questItem; }
            set { questItem = value; }
        }

        // Methods

        public override string ToString()
        {
            return $"Quest Name: {name}\nAmount Required: {requiredAmount}\nCompletion Status: {(Complete ? "Complete" : "In progress")}\nRemaining Amount: {RemainingAmount}\n\nRequired Quest Item Details:\n{QuestItem.ToString()}";
        }

    }
}
