# BetterPGTracker

A project to better display PureGym attendance data. Developed as a personal project for learning purposes, provided as is with no affiliation to PureGym. The project relies on the undocumented PureGym API which should be polled at your own risk.

## Motivation
The data offered in the PureGym app is limited to a narrow window of hours and offers little detail and granularity.
Seeking to address this, the BetterPGTracker project polls the (undocumented) PureGym API to gather live gym attendance data for each gym, store it in a Postgres backend, and re-graph it with enhanced definition.

## Mechanism & Technology

The mechanism is straightforward. A .NET background service periodically: grabs an auth token, fetches the current list of online gyms, and iterates through the list of gyms to obtain and store each gym's attendance data in a Postgres instance. This stored data is then exposed using an ASP.NET API.
A simple Blazor app utilises the API to graph the data, offering a weekly overview and a per-day view.

![Screenshot of Blazor app with fake data](docs/screenshot.png)