using System;
using System.Collections.Generic;
using SwiftShip.Models;
using SwiftShip.Services;
using SwiftShip.Utils;

namespace SwiftShip.UI
{
    /// <summary>
    /// Shared helpers for rendering shipment details, collecting shipment input,
    /// and displaying breakdowns — used across all role-based menus.
    /// </summary>
    public static class ShipmentUI
    {
        // ── Display a single shipment summary row ─────────────────────────────
        public static void PrintShipmentRow(Shipment s)
        {
            string statusColor = s.Status switch
            {
                "delivered"  => "\x1b[32m",
                "in_transit" => "\x1b[33m",
                "cancelled"  => "\x1b[31m",
                _            => "\x1b[36m",
            };
            Console.WriteLine($"  {s.ShipmentCode,-20} {statusColor}{s.Status,-12}\x1b[0m " +
                              $"{s.SourceCity,-12} → {s.DestinationCity,-12} ₹{s.EstimatedCost,8:F0}  {s.CreatedAt:dd MMM yyyy}");
        }

        // ── Display shipment table header ─────────────────────────────────────
        public static void PrintShipmentTableHeader()
        {
            Console.WriteLine($"\x1b[1m  {"CODE",-20} {"STATUS",-12} {"ROUTE",-28} {"COST",8}  {"DATE"}\x1b[0m");
            Console.WriteLine($"  {new string('─', 75)}");
        }

        // ── Display full shipment detail card ─────────────────────────────────
        public static void PrintShipmentDetail(Shipment s, string updatedByName = "")
        {
            ConsoleHelper.PrintHeader($"Shipment: {s.ShipmentCode}");

            string typeBadge = s.DeliveryType == "express" ? "⚡ Express" : "📦 Standard";
            Console.WriteLine($"\n  {typeBadge}   Status: \x1b[33m{s.Status.ToUpper()}\x1b[0m");
            Console.WriteLine();

            Console.WriteLine($"  \x1b[1mSender\x1b[0m");
            Console.WriteLine($"    {s.SenderName} | {s.SenderPhone}");
            Console.WriteLine($"    {s.SenderAddress}, {s.SourceCity}");
            Console.WriteLine();

            Console.WriteLine($"  \x1b[1mReceiver\x1b[0m");
            Console.WriteLine($"    {s.ReceiverName} | {s.ReceiverPhone}");
            Console.WriteLine($"    {s.ReceiverAddress}, {s.DestinationCity}");
            Console.WriteLine();

            Console.WriteLine($"  \x1b[1mPackage\x1b[0m");
            Console.WriteLine($"    Weight : {s.WeightKg} kg");
            Console.WriteLine($"    Distance: {s.DistanceKm} km");
            Console.WriteLine();

            Console.WriteLine($"  \x1b[1mCost & Delivery\x1b[0m");
            Console.WriteLine($"    Estimated Cost    : \x1b[33m₹{s.EstimatedCost:F0}\x1b[0m");
            Console.WriteLine($"    Estimated Delivery: {s.EstimatedDaysMin}–{s.EstimatedDaysMax} days");
            Console.WriteLine();

            Console.WriteLine($"  Created  : {s.CreatedAt:dd MMM yyyy HH:mm}");
            Console.WriteLine($"  Updated  : {s.UpdatedAt:dd MMM yyyy HH:mm}");

            // Status timeline
            var history = StatusUpdateService.GetShipmentHistory(s.Id);
            ConsoleHelper.PrintSubHeader("Status Timeline");
            ConsoleHelper.PrintStatusTimeline(history);
        }

        // ── Collect shipment creation input ───────────────────────────────────
        public static (string?, Shipment?) CollectShipmentInput(string createdBy)
        {
            ConsoleHelper.PrintSubHeader("Sender Details");
            string senderName    = ConsoleHelper.Prompt("Sender Full Name");
            string senderPhone   = ConsoleHelper.Prompt("Sender Phone (10-digit)");
            string senderAddress = ConsoleHelper.Prompt("Sender Address");

            Console.WriteLine($"\n  Supported cities: \x1b[36m{ShippingCalculator.ListCities()}\x1b[0m");
            string sourceCity = ConsoleHelper.Prompt("Source City");

            ConsoleHelper.PrintSubHeader("Receiver Details");
            string receiverName    = ConsoleHelper.Prompt("Receiver Full Name");
            string receiverPhone   = ConsoleHelper.Prompt("Receiver Phone (10-digit)");
            string receiverAddress = ConsoleHelper.Prompt("Receiver Address");
            string destCity        = ConsoleHelper.Prompt("Destination City");

            ConsoleHelper.PrintSubHeader("Package Details");
            string weightStr = ConsoleHelper.Prompt("Weight (kg)");
            if (!float.TryParse(weightStr, out float weight))
                return ("Invalid weight value.", null);

            string deliveryType = ConsoleHelper.Prompt("Delivery Type (standard / express)").ToLower();

            // Show estimate before confirming
            try
            {
                int dist = ShippingCalculator.CalculateDistance(sourceCity, destCity);
                var est  = ShippingCalculator.Calculate(dist, weight, deliveryType);
                ConsoleHelper.PrintSubHeader("Cost Estimate");
                PrintEstimateBreakdown(est, deliveryType);
                if (!ConsoleHelper.Confirm("Confirm and create this shipment?"))
                    return ("Shipment creation cancelled.", null);
            }
            catch (ArgumentException ex) { return (ex.Message, null); }

            Shipment? ship = null;
            string? err = null;
            try
            {
                ship = ShipmentService.CreateShipment(
                    senderName, senderPhone, senderAddress, sourceCity,
                    receiverName, receiverPhone, receiverAddress, destCity,
                    weight, deliveryType, createdBy);
            }
            catch (Exception ex)
            {
                err = ex.Message;
            }

            return (err, ship);
        }

        // ── Estimate breakdown display ─────────────────────────────────────────
        public static void PrintEstimateBreakdown(ShippingEstimate est, string deliveryType)
        {
            Console.WriteLine($"  Distance        : {est.DistanceKm} km");
            Console.WriteLine($"  Subtotal        : ₹{est.Subtotal:F2}");
            Console.WriteLine($"  GST (18%)       : ₹{est.Gst:F2}");
            Console.WriteLine($"  Fuel Surcharge  : ₹{est.FuelSurcharge:F2}");
            Console.WriteLine($"\x1b[33m  Total Cost      : ₹{est.Cost:F0}\x1b[0m");
            Console.WriteLine($"  Delivery        : {est.EstimatedDaysMin}–{est.EstimatedDaysMax} days ({deliveryType})");
        }

        // ── Update status helper ──────────────────────────────────────────────
        public static void PromptUpdateStatus(Shipment shipment, string userId)
        {
            string[] statuses = { "pending", "processing", "in_transit", "delivered", "cancelled" };
            ConsoleHelper.PrintSubHeader("Update Status");
            for (int i = 0; i < statuses.Length; i++)
                Console.WriteLine($"  [{i + 1}] {statuses[i]}");
            Console.Write($"\x1b[33m  → \x1b[0m");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > statuses.Length)
            {
                ConsoleHelper.PrintError("Invalid selection.");
                return;
            }
            string newStatus = statuses[choice - 1];
            string notes     = ConsoleHelper.Prompt("Notes (optional, press Enter to skip)");

            try
            {
                StatusUpdateService.UpdateShipmentStatus(shipment.ShipmentCode, newStatus, userId, notes);
                ConsoleHelper.PrintSuccess($"Status updated to '{newStatus}'.");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
        }
    }
}