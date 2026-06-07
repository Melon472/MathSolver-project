using MathSolverLibrary.Models;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;


namespace MathSolverLibrary.IO
{
    public class XmlDataService
    {
        private readonly XmlSerializer serializer = new(typeof(MathProblem));


        public void Save(string filePath, MathProblem data)
        {
            using var stream = File.Create(filePath);
            serializer.Serialize(stream, data);
        }


        public MathProblem Load(string filePath)
        {
            using var stream = File.OpenRead(filePath);
            return (MathProblem)serializer.Deserialize(stream);
        }
    }
}