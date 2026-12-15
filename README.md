# myHeatingViewer

<div align="center">

![Icon](myHeatingViewer/images/icon.png)

</div>

This apps main task is to allow you to visualise how the heating system is working and help you make decisions on how to use the system more efficiently.

<h1><b><u> 

Introduction

</u></b></h1>

<h2>

Thermal stratification

</h2>

This is the term for the uneven distribution of temperature inside the building. This phenomenon occurs when different layers of air have varying temperatures, leading to warm air rising and cold air settling, resulting in temperature differences throughout the building. There are many causes for this like airflow, oversized heating, thermostat placement and so on. myHeatingViewer will be able to help identify issue in the heating of the large room. The room is around 400m3 with a tall ceiling.

<h2>

Feeling Temperature

</h2>

No two people’s metabolic rate, body composition, hormonal influence and blood circulation works the same and therefore we all feel temperature differently. If we took the same person and they sat in one part of the building, they could feel warm but if the same person was to sit in another part, they could feel cold. Another person may feel warm on both areas while another cold in both areas.

<h1><b><u> 

The App

</u></b></h1>

The data is all stored in several individual csv files. The data comes from many sources as follows

<li>
ChurchE.CSV </li>
<tab><ol>
o	The half hourly electricity readings from the Church SMETS2 smart meter.
</tab></ol>

•	Outside.csv
o	Temperature readings read every 5 minutes from a temperature sensor outside the hall facing the garden.
•	Gallery.csv
o	Temperature readings read every 5 minutes from a temperature sensor in the gallery.
•	Middle.csv
o	Temperature readings read every 5 minutes from a temperature sensor in the centre of the church attached to a pew.
•	Sanctuary.csv
o	Temperature readings read every 5 minutes from a temperature sensor on the sanctuary.
•	Thermostat.csv
o	Temperature readings read every 5 minutes from a temperature sensor which is next to the heating system sensor. This is a calibrated sensor to check that the heating system sensor is reading the correct temperature.
•	Heatmiser.csv
o	This is from the heating system controller that is recorded every 1 minute. It records the 
	Actual room temperature
	Church sensor temperature which appears to be the same as room temperature. 
	The state it believes the heating system is in, not sure if this is actually telling the real state or the state it believes the system is in:
•	Off
•	Pre-Heating
•	Heating

</li></ol>


Items to note 
<ol><li>

•	The clock of truth used is the Electricity smart meter clock. 
•	Thermostat.csv is used as the file to tell us what days are available to study. Not all days will have all parts of data. The heating system was only switched on at 1200 on 21 October 2026.
•	When we chart the system state, we convert the words to numbers as follows
o	0 = Off
o	2 = Pre-Heating
o	4 = Heating

</li></ol>


