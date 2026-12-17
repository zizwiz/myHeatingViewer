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

<h2>The App</h2>
The data is all stored in several individual csv files. The data
comes from many sources as follows<br>
<br>
<ul>
<li>ChurchE.CSV</li>
<ul>
<li>The half hourly electricity readings from the Church SMETS2
smart meter.</li>
</ul>
<ul>
<li>Outside.csv</li>
<ul>
<li>Temperature readings read every 5 minutes from a temperature
sensor outside the hall facing the garden.</li>
</ul>
<li>Gallery.csv</li>
<ul>
<li>Temperature readings read every 5 minutes from a temperature
sensor in the gallery.</li>
</ul>
<li>Middle.csv</li>
<ul>
<li>Temperature readings read every 5 minutes from a temperature
sensor in the centre of the church attached to a pew.</li>
</ul>
<li>Sanctuary.csv</li>
<ul>
<li>Temperature readings read every 5 minutes from a temperature
sensor on the sanctuary.</li>
</ul>
<li>Thermostat.csv</li>
<ul>
<li>Temperature readings read every 5 minutes from a temperature
sensor which is next to the heating system sensor. This is a
calibrated sensor to check that the heating system sensor is
reading the correct temperature.</li>
</ul>
<li>Heatmiser.csv</li>
<ul>
<li>This is from the heating system controller that is recorded
every 1 minute. It records the </li>
<ul>
<li>Actual room temperature</li>
<li>Church sensor temperature which appears to be the same as
room temperature. </li>
<li>The state it believes the heating system is in, not sure
if this is actually telling the real state or the state it
believes the system is in:</li>
<ul>
<li>Off</li>
<li>Pre-Heating</li>
<li>Heating</li>
</ul>
</ul>
</ul>
</ul>
<br>
<h3>Items to note </h3>
<ul>
<li>The clock of truth used is the Electricity smart meter clock.
</li>
<li>Thermostat.csv is used as the file to tell us what days are
available to study. Not all days will have all parts of data.
The heating system was only switched on at 1200 on 21 October
2026.</li>
<li>When we chart the system state, we convert the words to
numbers as follows</li>
<ul>
<li>0 = Off</li>
<li>2 = Pre-Heating</li>
<li>4 = Heating</li>
</ul>
</ul><p>

# How it works.
Open the app and you will have the following GUI which opens on the Chart tab.

![Open View](myHeatingViewer/images/open_view.png)

The settings tab is where we can<br>
<ul>
<li>Change the colours of the lines we are charting.</li>
<li>Scale the Y-axis to suit our data.</li>
<li>Change how we show electricity either as Power (kW) or Energy
(kWh) used in a time period.</li>
<li>Configure CSV File is only for admin usage and is of no use
when viewing files.</li>
</ul><p>

![Settings View](myHeatingViewer/images/settings_view.png)

Returning to the Chart tab we can now load and view some data. Click on the Load Data button and we will now be able to browse to the folder where the data is. The data is kept in folder called Data

![Folder View](myHeatingViewer/images/folder_view.png)

Now we get the years that are found in the thermostat.csv file.

![Bottom View](myHeatingViewer/images/Bottom_view.png)

Clicking on the year, brings up the available months, clicking on the months brings up the available days and clicking on the day will bring up all the items we can chart.

![Bottom View Filled](myHeatingViewer/images/Bottom_view_filled.png)

If we click on all the chartable items and click on Draw Chart we will get the following chart

![Chart View](myHeatingViewer/images/chart_view.png)

We can now look at each item in turn to explain what each is. The Y-Axis is adjusted (in the settings menu) for each item we are looking at to make the chart readable.

 <h3>Heatmiser</h3>
This will show us 4 items of data:<br>
<ul>
<li>H_Set temp is the comfort level the room as been set to get to
in the chart below the orange line shows us the comfort level
was set for either 9°C or 16°C.</li>
<li>H_Church Sensor shows us what the sensor reads as the room
temperature. This is a large room and there is only one sensor
so we need to understand that this only measures the temperature
in that area and not in the whole church.</li>
<li>H_Actual Temp appears to be the same as the H_Church Sensor
and is drawn behind the purple line and therefore not visible.</li>
<li>H_State this is the state that the system believes it is in,
not sure if this is actually telling the real state or the state
it believes the system is in:</li>
<ul>
<li>0 = Off</li>
<li>2 = Pre-Heating</li>
<li>4 = Heating</li>
</ul>
</ul><p>

![Heatmiser Chart](myHeatingViewer/images/heatmiser_chart.png)

<h3>Electricity</h3>

Here we can see the kWh or kW depending on what setting we have set. This data is recorded every half hour and shows the value for the preceding half hour e.g if we look at 1800 this shows all usage between 1730 and 1800.

Note: that the yellow background indicates sunrise to sunset and will change every day as the seasons change. This is included as in summer when the sun shines, we can see how much less electricity we import from the grid. Unfortunately, heating is on in winter when the sun does not have much power and mostly hidden by clouds. 

![Electricity Chart](myHeatingViewer/images/electricity_chart.png)

<h3>Gallery, Middle, Outside, Sanctuary and Thermostat</h3>

These are all temperature sensors as described earlier and are show here on the same chart. We can see that in some areas of the building the temperature can be around 2,5°C or more different at the same time. 

![The Rest Chart](myHeatingViewer/images/the_rest_chart.png)

 <h3>Other Features</h3>
<br>
Crosshairs<br>
<ul>
<li>Click the left mouse button will add a versicle dotted line. </li>
<li>To move the line just click in a different area of the chart.
</li>
<li>To clear the line, you can click the Clear Crosshairs button.</li>
</ul><p>

![Other Features](myHeatingViewer/images/other_features.png)

<h3>Zoom</h3>

Sometimes you may wish to zoom into the chart to see more detail. To do this, click the left mouse button and drag is across the area you want to zoom. You will see a shadow appear indicating the area that will be zoomed. By default, only the x-axis is zoomed. If you wish to also zoom the Y-Axis then check the box on the UI. To reset zoom back to 1:1 click the Reset Zoom button.

![Zoom](myHeatingViewer/images/zoom.png)

<h3>Save Chart</h3> 

To save the chart click on the Save Chart button and you will get an image of just the chart as shown below.

![Saved Chart](myHeatingViewer/images/saved_chart.png)


