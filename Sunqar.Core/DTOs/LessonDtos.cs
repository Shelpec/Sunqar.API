namespace Sunqar.Core.DTOs;

// Для детального просмотра одного урока
public class LessonDetailsDto
{
    public Guid Id
    {
        get; set; }
    public string Title
    {
        get; set; }
    public int Order
    {
        get; set; }
    public string VideoUrl
    {
        get; set; }
    public string TheoryText
    {
        get; set; }
    public Guid CourseId
    {
        get; set; }
    }

    // Для создания нового урока
    public class LessonCreateDto
    {
        public string Title
        {
        get; set; }
    public int Order
        {
        get; set; }
    public string VideoUrl
        {
        get; set; }
    public string TheoryText
        {
        get; set; }
        }

        // Для обновления урока
        public class LessonUpdateDto
        {
            public string Title
            {
        get; set; }
    public int Order
            {
        get; set; }
    public string VideoUrl
            {
        get; set; }
    public string TheoryText
            {
        get; set; }
            }