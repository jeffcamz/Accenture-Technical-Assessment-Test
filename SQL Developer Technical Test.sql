--Section 1 
--1
Select TOP 3 e.name, e.department, SUM(net_salary) AS Total_Salary 
from Employees e JOIN Payroll p ON e.employee_id = p.employee_id
Group By e.name, e.department 
Order by Total_Salary DESC;

--2
Select e.department ,SUM(gross_salary) AS Total_Gross_Salary,
SUM(tax_amount) AS Total_Tax,
Avg(net_salary) AS Average_Net_Pay
from Employees e JOIN Payroll p ON e.employee_id = p.employee_id
Group By e.department;

--Section 2

--3
Select e.name, d.pay_date AS missed_pay from Employees e Cross JOIN (SELECT DISTINCT pay_date from Payroll) d
Where not exists (select * from Payroll p where p.employee_id = e.employee_id and d.pay_date = p.pay_date);
--4
select e.name, MAX(p.pay_date) As Recent_payment from Employees e join payroll p 
ON e.employee_id = p.employee_id group by e.name
Order by Recent_payment Desc; 

--Section 3
--5
/*
A composite index on pay_date and employee_id efficiently covers both filtering and aggregation. 
Since Payroll_id is already the Primary Key, additional indexes are unnecessary and would only slow 
down INSERT, UPDATE, and DELETE operations. Focusing the index on these two fields optimizes
performance while minimizing overhead for aggregate functions like SUM and AVG.
*/

--6
/*
First, the query returns all fields, many of which are unnecessary; this increases 
load times and slows down the overall result retrieval. Additionally, using the 
YEAR() function to filter for 2024 data is inefficient, as it forces the database 
to perform a calculation on every single row (a 'full table scan').

It would be significantly more efficient to use range operators,
such as >= '2024-01-01' and <= '2024-12-31'. Wrapping the pay_date column in a function 
prevents the database from utilizing any existing index on that field, whereas range 
comparisons allow the engine to perform a much faster index seek.
*/

SELECT * from Employees;

 select * from Payroll;