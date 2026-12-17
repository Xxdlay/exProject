using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace QuizApp
{
    class QuizStorage
    {
        private string _usersFile = "users.json";
        private string _questionsFile = "questions.json";
        private string _resultsFile = "results.json";
        private JsonSerializerOptions _options;

        public QuizStorage()
        {
            _options = new JsonSerializerOptions();
            _options.WriteIndented = true;
        }

        public List<User> LoadUsers()
        {
            if (!File.Exists(_usersFile))
            {
                return new List<User>();
            }

            string json = File.ReadAllText(_usersFile);
            List<User> list = JsonSerializer.Deserialize<List<User>>(json, _options);
            if (list == null)
            {
                return new List<User>();
            }
            return list;
        }

        public void SaveUsers(List<User> users)
        {
            string json = JsonSerializer.Serialize(users, _options);
            File.WriteAllText(_usersFile, json);
        }

        public List<Question> LoadQuestions()
        {
            if (!File.Exists(_questionsFile))
            {
                List<Question> starter = CreateNewQuestions();
                SaveQuestions(starter);
                return starter;
            }

            string json = File.ReadAllText(_questionsFile);
            List<Question> list = JsonSerializer.Deserialize<List<Question>>(json, _options);
            if (list == null)
            {
                return new List<Question>();
            }
            return list;
        }

        public void SaveQuestions(List<Question> questions)
        {
            string json = JsonSerializer.Serialize(questions, _options);
            File.WriteAllText(_questionsFile, json);
        }

        public List<QuizResult> LoadResults()
        {
            if (!File.Exists(_resultsFile))
            {
                return new List<QuizResult>();
            }

            string json = File.ReadAllText(_resultsFile);
            List<QuizResult> list = JsonSerializer.Deserialize<List<QuizResult>>(json, _options);
            if (list == null)
            {
                return new List<QuizResult>();
            }
            return list;
        }

        public void SaveResults(List<QuizResult> results)
        {
            string json = JsonSerializer.Serialize(results, _options);
            File.WriteAllText(_resultsFile, json);
        }

        private List<Question> CreateNewQuestions()
        {
            List<Question> list = new List<Question>();

            // History (20 вопросов)
            AddItem(list, "History", "Which empire was ruled by Julius Caesar before his assassination?",
                new string[] { "Roman Republic", "Ottoman Empire", "Byzantine Empire", "Persian Empire" }, new int[] { 1 });
            AddItem(list, "History", "Which countries border Czechia? (multiple answers)",
                new string[] { "Germany", "Poland", "Austria", "Slovakia", "Hungary" }, new int[] { 1, 2, 3, 4 });
            AddItem(list, "History", "In which century did the Cold War mainly take place?",
                new string[] { "20th century", "18th century", "17th century", "15th century" }, new int[] { 1 });
            AddItem(list, "History", "Which document was signed in 1215 in England?",
                new string[] { "Magna Carta", "Bill of Rights", "Treaty of Versailles", "Peace of Westphalia" }, new int[] { 1 });
            AddItem(list, "History", "Which ancient wonder was located in Alexandria?",
                new string[] { "Lighthouse of Alexandria", "Colossus of Rhodes", "Hanging Gardens", "Temple of Artemis" }, new int[] { 1 });
            AddItem(list, "History", "Which of these were Allied powers in WWII? (multiple answers)",
                new string[] { "United Kingdom", "United States", "Italy", "Soviet Union" }, new int[] { 1, 2, 4 });
            AddItem(list, "History", "Who invented the movable-type printing press in Europe?",
                new string[] { "Johannes Gutenberg", "Leonardo da Vinci", "Isaac Newton", "Galileo Galilei" }, new int[] { 1 });
            AddItem(list, "History", "Which wall fell in November 1989?",
                new string[] { "Berlin Wall", "Hadrian's Wall", "Great Wall", "Antonine Wall" }, new int[] { 1 });
            AddItem(list, "History", "Who was the first monarch of the United Kingdom to celebrate a Platinum Jubilee?",
                new string[] { "Elizabeth II", "Victoria", "George III", "George V" }, new int[] { 1 });
            AddItem(list, "History", "Which civilizations existed in the Americas before Columbus? (multiple answers)",
                new string[] { "Maya", "Inca", "Aztec", "Phoenician" }, new int[] { 1, 2, 3 });
            AddItem(list, "History", "In which city was the Titanic built?",
                new string[] { "Belfast", "Liverpool", "Glasgow", "Southampton" }, new int[] { 1 });
            AddItem(list, "History", "Which treaty ended World War I with Germany?",
                new string[] { "Treaty of Versailles", "Treaty of Utrecht", "Treaty of Ghent", "Treaty of Tordesillas" }, new int[] { 1 });
            AddItem(list, "History", "Who led the expedition that completed the first circumnavigation of the Earth?",
                new string[] { "Ferdinand Magellan's expedition", "James Cook", "Vasco da Gama", "Amerigo Vespucci" }, new int[] { 1 });
            AddItem(list, "History", "Which of these were ancient Greek city-states? (multiple answers)",
                new string[] { "Athens", "Sparta", "Carthage", "Corinth" }, new int[] { 1, 2, 4 });
            AddItem(list, "History", "What was the name of the first artificial Earth satellite launched in 1957?",
                new string[] { "Sputnik 1", "Apollo 11", "Voyager 1", "Explorer 1" }, new int[] { 1 });
            AddItem(list, "History", "Which dynasty ruled China during the construction of much of the Great Wall we see today?",
                new string[] { "Ming dynasty", "Tang dynasty", "Yuan dynasty", "Shang dynasty" }, new int[] { 1 });
            AddItem(list, "History", "In which year did humans first land on the Moon?",
                new string[] { "1969", "1961", "1972", "1965" }, new int[] { 1 });
            AddItem(list, "History", "Which of these events happened in the 20th century? (multiple answers)",
                new string[] { "Moon landing", "Fall of the Berlin Wall", "Battle of Waterloo", "World War I" }, new int[] { 1, 2, 4 });
            AddItem(list, "History", "Who wrote 'The Prince' in the 16th century?",
                new string[] { "Niccolo Machiavelli", "Thomas Hobbes", "John Locke", "Jean-Jacques Rousseau" }, new int[] { 1 });
            AddItem(list, "History", "Which empire was centered in Istanbul after 1453?",
                new string[] { "Ottoman Empire", "Roman Empire", "Holy Roman Empire", "Mongol Empire" }, new int[] { 1 });

            // Geography (20 вопросов)
            AddItem(list, "Geography", "Which strait separates Europe and Africa at its narrowest point?",
                new string[] { "Strait of Gibraltar", "Bering Strait", "Bosporus Strait", "Strait of Malacca" }, new int[] { 1 });
            AddItem(list, "Geography", "Which of these cities are capitals? (multiple answers)",
                new string[] { "Prague", "Vienna", "Barcelona", "Bratislava" }, new int[] { 1, 2, 4 });
            AddItem(list, "Geography", "Which desert is the largest hot desert in the world?",
                new string[] { "Sahara", "Gobi", "Atacama", "Kalahari" }, new int[] { 1 });
            AddItem(list, "Geography", "Which country has the longest coastline in the world?",
                new string[] { "Canada", "Russia", "Norway", "Australia" }, new int[] { 1 });
            AddItem(list, "Geography", "On which river does Vienna stand?",
                new string[] { "Danube", "Rhine", "Elbe", "Vistula" }, new int[] { 1 });
            AddItem(list, "Geography", "Which of these are South American countries? (multiple answers)",
                new string[] { "Brazil", "Peru", "Mexico", "Chile" }, new int[] { 1, 2, 4 });
            AddItem(list, "Geography", "What is the smallest independent state in the world by area?",
                new string[] { "Vatican City", "Monaco", "San Marino", "Liechtenstein" }, new int[] { 1 });
            AddItem(list, "Geography", "Which mountain range separates Europe from Asia in part?",
                new string[] { "Ural Mountains", "Andes", "Rockies", "Atlas Mountains" }, new int[] { 1 });
            AddItem(list, "Geography", "Which ocean lies to the west of North and South America?",
                new string[] { "Pacific Ocean", "Atlantic Ocean", "Indian Ocean", "Southern Ocean" }, new int[] { 1 });
            AddItem(list, "Geography", "Which of these are Nordic countries? (multiple answers)",
                new string[] { "Sweden", "Norway", "Finland", "Portugal" }, new int[] { 1, 2, 3 });
            AddItem(list, "Geography", "What is the capital city of Australia?",
                new string[] { "Canberra", "Sydney", "Melbourne", "Perth" }, new int[] { 1 });
            AddItem(list, "Geography", "Which African lake is famous for being one of the African Great Lakes?",
                new string[] { "Lake Victoria", "Lake Baikal", "Lake Superior", "Lake Titicaca" }, new int[] { 1 });
            AddItem(list, "Geography", "Which country consists of four home nations including Wales and Scotland?",
                new string[] { "United Kingdom", "Ireland", "Netherlands", "Denmark" }, new int[] { 1 });
            AddItem(list, "Geography", "Which of these are seas rather than oceans? (multiple answers)",
                new string[] { "Mediterranean Sea", "Black Sea", "Red Sea", "Arctic" }, new int[] { 1, 2, 3 });
            AddItem(list, "Geography", "What is the capital of Canada?",
                new string[] { "Ottawa", "Toronto", "Vancouver", "Montreal" }, new int[] { 1 });
            AddItem(list, "Geography", "Which peninsula is shared by Spain and Portugal?",
                new string[] { "Iberian Peninsula", "Balkan Peninsula", "Italian Peninsula", "Sinai Peninsula" }, new int[] { 1 });
            AddItem(list, "Geography", "Which river flows through London?",
                new string[] { "Thames", "Seine", "Tiber", "Tagus" }, new int[] { 1 });
            AddItem(list, "Geography", "Which of these countries are in Central Europe? (multiple answers)",
                new string[] { "Czechia", "Austria", "Switzerland", "Greece" }, new int[] { 1, 2, 3 });
            AddItem(list, "Geography", "What is the highest mountain in Africa?",
                new string[] { "Mount Kilimanjaro", "Mount Kenya", "Mount Elgon", "Ras Dashen" }, new int[] { 1 });
            AddItem(list, "Geography", "Which island nation is located southeast of India?",
                new string[] { "Sri Lanka", "Cyprus", "Malta", "Iceland" }, new int[] { 1 });

            // Biology (20 вопросов)
            AddItem(list, "Biology", "Which organelle is known as the powerhouse of the cell?",
                new string[] { "Mitochondrion", "Ribosome", "Golgi apparatus", "Lysosome" }, new int[] { 1 });
            AddItem(list, "Biology", "Which of these are organelles found in plant cells? (multiple answers)",
                new string[] { "Chloroplast", "Cell wall", "Centriole", "Large central vacuole" }, new int[] { 1, 2, 4 });
            AddItem(list, "Biology", "What molecule carries genetic instructions in most organisms?",
                new string[] { "DNA", "RNA", "ATP", "Keratin" }, new int[] { 1 });
            AddItem(list, "Biology", "Which process converts glucose and oxygen into energy in cells?",
                new string[] { "Cellular respiration", "Transpiration", "Osmosis", "Fermentation" }, new int[] { 1 });
            AddItem(list, "Biology", "Which of these are blood components? (multiple answers)",
                new string[] { "Red blood cells", "White blood cells", "Platelets", "Neurons" }, new int[] { 1, 2, 3 });
            AddItem(list, "Biology", "Which vitamin is produced in human skin under sunlight?",
                new string[] { "Vitamin D", "Vitamin C", "Vitamin K", "Vitamin B12" }, new int[] { 1 });
            AddItem(list, "Biology", "Which kingdom do mushrooms belong to?",
                new string[] { "Fungi", "Plantae", "Animalia", "Protista" }, new int[] { 1 });
            AddItem(list, "Biology", "Which blood vessels carry blood away from the heart?",
                new string[] { "Arteries", "Veins", "Capillaries", "Lymph vessels" }, new int[] { 1 });
            AddItem(list, "Biology", "Which pigment gives plants their green color?",
                new string[] { "Chlorophyll", "Melanin", "Hemoglobin", "Carotene" }, new int[] { 1 });
            AddItem(list, "Biology", "Which of these are vertebrate groups? (multiple answers)",
                new string[] { "Amphibians", "Reptiles", "Birds", "Insects" }, new int[] { 1, 2, 3 });
            AddItem(list, "Biology", "Where does protein synthesis primarily take place in a cell?",
                new string[] { "Ribosome", "Nucleolus", "Vacuole", "Peroxisome" }, new int[] { 1 });
            AddItem(list, "Biology", "Which organ in the human body produces insulin?",
                new string[] { "Pancreas", "Liver", "Spleen", "Gallbladder" }, new int[] { 1 });
            AddItem(list, "Biology", "What type of organism makes its own food using light or chemical energy?",
                new string[] { "Autotroph", "Heterotroph", "Saprophyte", "Parasite" }, new int[] { 1 });
            AddItem(list, "Biology", "Which of these are parts of the human nervous system? (multiple answers)",
                new string[] { "Brain", "Spinal cord", "Peripheral nerves", "Alveoli" }, new int[] { 1, 2, 3 });
            AddItem(list, "Biology", "In which part of a plant does photosynthesis mainly occur?",
                new string[] { "Leaves", "Roots", "Bark", "Seeds" }, new int[] { 1 });
            AddItem(list, "Biology", "Which gas do plants absorb from the atmosphere for photosynthesis?",
                new string[] { "Carbon dioxide", "Oxygen", "Nitrogen", "Argon" }, new int[] { 1 });
            AddItem(list, "Biology", "Which part of a flower produces pollen?",
                new string[] { "Anther", "Stigma", "Ovary", "Sepal" }, new int[] { 1 });
            AddItem(list, "Biology", "Which of these are nucleic acids or related to genetics? (multiple answers)",
                new string[] { "DNA", "RNA", "Gene", "Enamel" }, new int[] { 1, 2, 3 });
            AddItem(list, "Biology", "Which human organ filters waste from blood to produce urine?",
                new string[] { "Kidney", "Lung", "Heart", "Thyroid" }, new int[] { 1 });
            AddItem(list, "Biology", "What is the basic structural and functional unit of all living organisms?",
                new string[] { "Cell", "Atom", "Tissue", "Organelle" }, new int[] { 1 });

            return list;
        }

        private void AddItem(List<Question> list, string category, string text, string[] ans, int[] correct)
        {
            Question q = new Question();
            q.Category = category;
            q.Text = text;
            for (int i = 0; i < ans.Length; i++)
            {
                q.Answers.Add(ans[i]);
            }
            for (int i = 0; i < correct.Length; i++)
            {
                q.CorrectAnswers.Add(correct[i]);
            }
            list.Add(q);
        }
    }
}