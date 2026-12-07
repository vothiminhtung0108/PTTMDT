var	daysOfWeek	=	new	Array("Mon","Tues","Wed","Thur","Fri");	
daysOfWeek.push("Sat");	
daysOfWeek.unshift("Sun");
document.write(daysOfWeek+"<br>");	

document.write("<table	border=1>");	
document.write("<tr>");	
for	(var	i	=	0;	i	<	daysOfWeek.length;	i++){	
    if	(daysOfWeek[i].length	<	4)	
    day	=	daysOfWeek[i];	
    else	
    day	=	"<em>"	+	daysOfWeek[i]	+	"</em>";	
    document.write("<th>"	+	day	+	"</th>");	
}	
document.write("</tr>");	
document.write("<tr>");
// Thêm ngày vào bảng //
for (var d = 1; d <= 30; d++) {

    if ((d - 1) % 7 == 0 && d != 1)
        document.write("</tr><tr>");

    document.write("<td>" + d + "</td>");
}
document.write("</tr>");
document.write("</table>");	


