console.log($(".modtype_assign").eq(4).find(".instancename").text());

$(".section").each(function(index, value)
{
    var topic = $(value).find(".sectionname").first().text().trim();
    var assignment = $(value).find(".modtype_assign");

    if (topic === "") return;

    if (assignment.length > 0)
    {
        console.log(topic + ": Có bài tập");

        assignment.each(function(index, value)
        {
            console.log($(value).find(".instancename").text());
            console.log($(value).find('[data-region="activity-dates"] div:contains("Due:")').text().trim());
        });
    }
    else
    {
        console.log(topic + ": Không có bài tập");
    }
});