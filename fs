# productivity_hub.py
from flask import Flask, render_template_string, request, jsonify
import json
from datetime import datetime, date
from pathlib import Path
from collections import defaultdict

app = Flask(__name__)
DATA_FILE = Path("productivity_data.json")

def load_data():
    if DATA_FILE.exists():
        return json.loads(DATA_FILE.read_text())
    return {
        "tasks": [],
        "log": [],
        "snippets": [],
        "brain_dump": [],
        "templates": [
            {
                "id": 1,
                "name": "Alarm Review",
                "priority": "high",
                "time": "2hr",
                "when": "today",
                "for": "Operations"
            },
            {
                "id": 2,
                "name": "SAP Data Extract",
                "priority": "medium",
                "time": "1hr",
                "when": "today",
                "for": "Finance"
            },
            {
                "id": 3,
                "name": "Site Data Cleansing",
                "priority": "medium",
                "time": "4hr",
                "when": "tomorrow",
                "for": "Data Team"
            }
        ]
    }

def save_data(data):
    DATA_FILE.write_text(json.dumps(data, indent=2, default=str))

HTML = '''
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Productivity Hub</title>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }
        
        body {
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', 'Roboto', sans-serif;
            background: #0f0f0f;
            color: #e0e0e0;
            font-size: 14px;
            line-height: 1.5;
            height: 100vh;
            overflow: hidden;
        }
        
        .app-container {
            display: grid;
            grid-template-rows: auto 1fr;
            height: 100vh;
        }
        
        /* Header */
        .header {
            background: #1a1a1a;
            border-bottom: 1px solid #333;
            padding: 15px 20px;
        }
        
        .header-content {
            display: flex;
            justify-content: space-between;
            align-items: center;
            max-width: 2000px;
            margin: 0 auto;
        }
        
        .app-title {
            font-size: 20px;
            font-weight: 700;
            color: #fff;
        }
        
        .header-right {
            display: flex;
            gap: 30px;
            align-items: center;
        }
        
        .stats-bar {
            display: flex;
            gap: 20px;
        }
        
        .stat-item {
            display: flex;
            align-items: center;
            gap: 8px;
            font-size: 12px;
        }
        
        .stat-value {
            font-weight: 700;
            font-size: 16px;
        }
        
        .stat-value.today { color: #ef4444; }
        .stat-value.done { color: #10b981; }
        .stat-value.snippets { color: #3b82f6; }
        
        /* Pomodoro Timer */
        .pomodoro {
            background: #232323;
            border: 1px solid #333;
            border-radius: 8px;
            padding: 12px 16px;
            display: flex;
            align-items: center;
            gap: 12px;
        }
        
        .timer-display {
            font-size: 24px;
            font-weight: 700;
            font-family: 'Courier New', monospace;
            color: #fff;
            min-width: 80px;
        }
        
        .timer-display.active { color: #10b981; }
        .timer-display.break { color: #3b82f6; }
        
        .timer-controls {
            display: flex;
            gap: 6px;
        }
        
        .timer-btn {
            background: #374151;
            border: none;
            color: #e0e0e0;
            padding: 6px 12px;
            border-radius: 4px;
            cursor: pointer;
            font-size: 11px;
            font-weight: 600;
            transition: all 0.2s;
        }
        
        .timer-btn:hover {
            background: #4b5563;
        }
        
        .timer-btn.start {
            background: #10b981;
            color: white;
        }
        
        .timer-btn.start:hover {
            background: #059669;
        }
        
        .timer-btn.stop {
            background: #ef4444;
            color: white;
        }
        
        .timer-btn.stop:hover {
            background: #dc2626;
        }
        
        .timer-label {
            font-size: 10px;
            color: #6b7280;
            text-transform: uppercase;
        }
        
        /* Main Layout */
        .main-layout {
            display: grid;
            grid-template-columns: 400px 1fr 350px;
            height: calc(100vh - 61px);
            overflow: hidden;
        }
        
        /* Task Input Section - Top of Left Panel */
        .panel {
            background: #1a1a1a;
            border-right: 1px solid #333;
            display: flex;
            flex-direction: column;
            overflow: hidden;
        }
        
        .panel.right {
            border-left: 1px solid #333;
            border-right: none;
        }
        
        .task-input-section {
            background: #232323;
            padding: 20px;
            border-bottom: 2px solid #333;
        }
        
        .section-title {
            font-size: 16px;
            font-weight: 600;
            margin-bottom: 15px;
            color: #fff;
            display: flex;
            align-items: center;
            gap: 8px;
        }
        
        /* Templates */
        .templates-section {
            margin-bottom: 15px;
        }
        
        .templates-grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 6px;
            margin-bottom: 10px;
        }
        
        .template-btn {
            background: #1a1a1a;
            border: 1px solid #333;
            color: #9ca3af;
            padding: 8px;
            border-radius: 4px;
            cursor: pointer;
            font-size: 11px;
            text-align: center;
            transition: all 0.2s;
        }
        
        .template-btn:hover {
            border-color: #3b82f6;
            color: #3b82f6;
        }
        
        .manage-templates-btn {
            width: 100%;
            background: #374151;
            border: 1px solid #333;
            color: #9ca3af;
            padding: 6px;
            border-radius: 4px;
            cursor: pointer;
            font-size: 10px;
            transition: all 0.2s;
        }
        
        .manage-templates-btn:hover {
            background: #4b5563;
        }
        
        .input-row {
            margin-bottom: 12px;
        }
        
        .input-row label {
            display: block;
            font-size: 11px;
            color: #9ca3af;
            margin-bottom: 4px;
            text-transform: uppercase;
            letter-spacing: 0.5px;
        }
        
        input[type="text"],
        select,
        textarea {
            width: 100%;
            background: #1a1a1a;
            border: 1px solid #333;
            color: #e0e0e0;
            padding: 10px;
            border-radius: 6px;
            font-size: 13px;
            font-family: inherit;
        }
        
        input:focus,
        select:focus,
        textarea:focus {
            outline: none;
            border-color: #3b82f6;
        }
        
        .input-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 10px;
        }
        
        button {
            background: #3b82f6;
            border: none;
            color: white;
            padding: 10px 20px;
            border-radius: 6px;
            cursor: pointer;
            font-size: 13px;
            font-weight: 600;
            transition: all 0.2s;
            width: 100%;
        }
        
        button:hover {
            background: #2563eb;
            transform: translateY(-1px);
        }
        
        button:active {
            transform: translateY(0);
        }
        
        button.secondary {
            background: #374151;
        }
        
        button.secondary:hover {
            background: #4b5563;
        }
        
        button.small {
            padding: 6px 12px;
            font-size: 11px;
            width: auto;
        }
        
        button.delete {
            background: #ef4444;
        }
        
        button.delete:hover {
            background: #dc2626;
        }
        
        button.complete {
            background: #10b981;
        }
        
        button.complete:hover {
            background: #059669;
        }
        
        /* Task List */
        .task-list-section {
            flex: 1;
            overflow-y: auto;
            padding: 15px;
        }
        
        .task-group {
            margin-bottom: 20px;
        }
        
        .task-group-title {
            font-size: 12px;
            font-weight: 600;
            color: #6b7280;
            text-transform: uppercase;
            letter-spacing: 1px;
            margin-bottom: 10px;
            display: flex;
            align-items: center;
            gap: 8px;
        }
        
        .task-count {
            background: #374151;
            padding: 2px 8px;
            border-radius: 10px;
            font-size: 10px;
        }
        
        .task-item {
            background: #232323;
            border: 1px solid #333;
            border-radius: 8px;
            padding: 12px;
            margin-bottom: 8px;
            transition: all 0.2s;
        }
        
        .task-item:hover {
            border-color: #3b82f6;
            transform: translateX(2px);
        }
        
        .task-header {
            display: flex;
            justify-content: space-between;
            align-items: start;
            margin-bottom: 8px;
        }
        
        .task-title {
            font-weight: 600;
            color: #fff;
            flex: 1;
        }
        
        .task-badges {
            display: flex;
            gap: 6px;
            margin-top: 8px;
            flex-wrap: wrap;
        }
        
        .badge {
            display: inline-block;
            padding: 3px 8px;
            border-radius: 4px;
            font-size: 10px;
            font-weight: 600;
            text-transform: uppercase;
            letter-spacing: 0.3px;
        }
        
        .badge.priority-high { background: #7f1d1d; color: #fca5a5; }
        .badge.priority-medium { background: #78350f; color: #fcd34d; }
        .badge.priority-low { background: #1e3a8a; color: #93c5fd; }
        .badge.time { background: #374151; color: #9ca3af; }
        .badge.stakeholder { background: #1e293b; color: #94a3b8; }
        
        .task-actions {
            display: flex;
            gap: 6px;
            margin-top: 10px;
        }
        
        .empty-state {
            text-align: center;
            padding: 40px 20px;
            color: #6b7280;
            font-style: italic;
        }
        
        /* Center Panel - Code Snippets */
        .center-panel {
            background: #0f0f0f;
            display: flex;
            flex-direction: column;
            overflow: hidden;
        }
        
        .search-bar {
            background: #1a1a1a;
            padding: 20px;
            border-bottom: 1px solid #333;
        }
        
        .search-input-container {
            position: relative;
        }
        
        .search-input {
            width: 100%;
            padding: 12px 40px 12px 16px;
            background: #232323;
            border: 1px solid #333;
            border-radius: 8px;
            color: #e0e0e0;
            font-size: 14px;
        }
        
        .search-icon {
            position: absolute;
            right: 12px;
            top: 50%;
            transform: translateY(-50%);
            color: #6b7280;
        }
        
        .filter-tabs {
            display: flex;
            gap: 8px;
            margin-top: 12px;
            flex-wrap: wrap;
        }
        
        .filter-tab {
            padding: 6px 12px;
            background: #232323;
            border: 1px solid #333;
            border-radius: 6px;
            cursor: pointer;
            font-size: 12px;
            color: #9ca3af;
            transition: all 0.2s;
        }
        
        .filter-tab.active {
            background: #3b82f6;
            color: white;
            border-color: #3b82f6;
        }
        
        .snippets-container {
            flex: 1;
            overflow-y: auto;
            padding: 20px;
        }
        
        .snippet-card {
            background: #1a1a1a;
            border: 1px solid #333;
            border-radius: 8px;
            padding: 16px;
            margin-bottom: 12px;
            transition: all 0.2s;
        }
        
        .snippet-card:hover {
            border-color: #3b82f6;
        }
        
        .snippet-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 10px;
        }
        
        .snippet-title {
            font-weight: 600;
            color: #fff;
            font-size: 14px;
        }
        
        .snippet-category {
            padding: 3px 8px;
            background: #374151;
            border-radius: 4px;
            font-size: 10px;
            color: #9ca3af;
            text-transform: uppercase;
        }
        
        .snippet-description {
            color: #9ca3af;
            font-size: 12px;
            margin-bottom: 10px;
        }
        
        .snippet-tags {
            display: flex;
            gap: 6px;
            flex-wrap: wrap;
            margin-bottom: 10px;
        }
        
        .tag {
            background: #232323;
            border: 1px solid #3b82f6;
            color: #60a5fa;
            padding: 2px 8px;
            border-radius: 12px;
            font-size: 10px;
            font-weight: 600;
        }
        
        .snippet-code {
            background: #0f0f0f;
            border: 1px solid #333;
            border-radius: 6px;
            padding: 12px;
            font-family: 'Courier New', monospace;
            font-size: 12px;
            color: #10b981;
            overflow-x: auto;
            margin-bottom: 10px;
            white-space: pre;
        }
        
        .snippet-actions {
            display: flex;
            gap: 8px;
        }
        
        /* Tags Input */
        .tags-input-container {
            position: relative;
        }
        
        .tags-display {
            display: flex;
            gap: 6px;
            flex-wrap: wrap;
            margin-bottom: 8px;
        }
        
        .tag-item {
            background: #232323;
            border: 1px solid #3b82f6;
            color: #60a5fa;
            padding: 4px 8px;
            border-radius: 12px;
            font-size: 11px;
            display: flex;
            align-items: center;
            gap: 6px;
        }
        
        .tag-remove {
            cursor: pointer;
            color: #ef4444;
            font-weight: bold;
        }
        
        .tag-input-row {
            display: flex;
            gap: 8px;
        }
        
        .tag-input-row input {
            flex: 1;
        }
        
        /* Right Panel - Log & Utilities */
        .utility-section {
            padding: 20px;
            border-bottom: 1px solid #333;
        }
        
        .brain-dump {
            background: #232323;
            border: 1px solid #333;
            border-radius: 8px;
            padding: 12px;
            color: #e0e0e0;
            font-size: 13px;
            min-height: 80px;
            resize: vertical;
        }
        
        .quick-questions {
            margin-top: 15px;
        }
        
        .question-card {
            background: #232323;
            border-left: 3px solid #f59e0b;
            padding: 10px;
            border-radius: 4px;
            margin-bottom: 8px;
            font-size: 11px;
        }
        
        .question-text {
            color: #fbbf24;
            font-weight: 600;
            margin-bottom: 4px;
        }
        
        .question-answer {
            color: #9ca3af;
        }
        
        .log-section {
            flex: 1;
            overflow-y: auto;
            padding: 20px;
        }
        
        .log-date-group {
            margin-bottom: 20px;
        }
        
        .log-date-header {
            font-size: 12px;
            font-weight: 600;
            color: #6b7280;
            margin-bottom: 10px;
            text-transform: uppercase;
            letter-spacing: 1px;
        }
        
        .log-entry {
            background: #232323;
            border-left: 3px solid #10b981;
            padding: 10px;
            border-radius: 4px;
            margin-bottom: 8px;
            font-size: 12px;
        }
        
        .log-task-name {
            color: #fff;
            font-weight: 600;
            margin-bottom: 4px;
        }
        
        .log-meta {
            display: flex;
            justify-content: space-between;
            font-size: 10px;
            color: #6b7280;
        }
        
        /* Scrollbar Styling */
        ::-webkit-scrollbar {
            width: 8px;
            height: 8px;
        }
        
        ::-webkit-scrollbar-track {
            background: #1a1a1a;
        }
        
        ::-webkit-scrollbar-thumb {
            background: #333;
            border-radius: 4px;
        }
        
        ::-webkit-scrollbar-thumb:hover {
            background: #444;
        }
        
        /* Add Snippet Form */
        .add-snippet-form {
            background: #232323;
            padding: 15px;
            border-radius: 8px;
            margin-bottom: 15px;
            border: 1px solid #333;
        }
        
        .form-actions {
            display: flex;
            gap: 8px;
            margin-top: 10px;
        }
        
        /* Keyboard Hint */
        .keyboard-hint {
            font-size: 10px;
            color: #6b7280;
            margin-top: 8px;
            text-align: center;
        }
        
        /* Copied Notification */
        .copied-notification {
            position: fixed;
            top: 20px;
            right: 20px;
            background: #10b981;
            color: white;
            padding: 12px 20px;
            border-radius: 8px;
            font-weight: 600;
            font-size: 13px;
            opacity: 0;
            transition: opacity 0.3s;
            pointer-events: none;
            z-index: 1000;
        }
        
        .copied-notification.show {
            opacity: 1;
        }
        
        /* Modal */
        .modal {
            display: none;
            position: fixed;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background: rgba(0, 0, 0, 0.8);
            z-index: 1000;
            align-items: center;
            justify-content: center;
        }
        
        .modal.show {
            display: flex;
        }
        
        .modal-content {
            background: #1a1a1a;
            border: 1px solid #333;
            border-radius: 12px;
            padding: 30px;
            max-width: 600px;
            width: 90%;
            max-height: 80vh;
            overflow-y: auto;
        }
        
        .modal-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 20px;
        }
        
        .modal-title {
            font-size: 20px;
            font-weight: 700;
            color: #fff;
        }
        
        .modal-close {
            background: none;
            border: none;
            color: #6b7280;
            font-size: 24px;
            cursor: pointer;
            padding: 0;
            width: auto;
        }
        
        .modal-close:hover {
            color: #fff;
            transform: none;
        }
        
        .template-list {
            margin-top: 20px;
        }
        
        .template-item {
            background: #232323;
            border: 1px solid #333;
            border-radius: 8px;
            padding: 12px;
            margin-bottom: 10px;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }
        
        .template-info {
            flex: 1;
        }
        
        .template-name {
            font-weight: 600;
            color: #fff;
            margin-bottom: 4px;
        }
        
        .template-details {
            font-size: 11px;
            color: #6b7280;
        }
    </style>
</head>
<body>
    <!-- Copied Notification -->
    <div id="copied-notification" class="copied-notification">✓ Copied to clipboard</div>
    
    <!-- Templates Modal -->
    <div id="templates-modal" class="modal">
        <div class="modal-content">
            <div class="modal-header">
                <div class="modal-title">📋 Manage Templates</div>
                <button class="modal-close" onclick="closeTemplatesModal()">×</button>
            </div>
            
            <div class="section-title">Add New Template</div>
            <div class="input-row">
                <label>Template Name</label>
                <input type="text" id="template-name" placeholder="e.g., Weekly Alarm Analysis">
            </div>
            
            <div class="input-grid">
                <div class="input-row">
                    <label>Priority</label>
                    <select id="template-priority">
                        <option value="high">High</option>
                        <option value="medium" selected>Medium</option>
                        <option value="low">Low</option>
                    </select>
                </div>
                
                <div class="input-row">
                    <label>Est. Time</label>
                    <select id="template-time">
                        <option value="15min">15 min</option>
                        <option value="30min">30 min</option>
                        <option value="1hr">1 hour</option>
                        <option value="2hr" selected>2 hours</option>
                        <option value="4hr">4 hours</option>
                        <option value="1day">1 day</option>
                        <option value="2-3days">2-3 days</option>
                        <option value="1week">1 week</option>
                    </select>
                </div>
            </div>
            
            <div class="input-grid">
                <div class="input-row">
                    <label>Default When</label>
                    <select id="template-when">
                        <option value="today" selected>Today</option>
                        <option value="tomorrow">Tomorrow</option>
                        <option value="later">Later</option>
                    </select>
                </div>
                
                <div class="input-row">
                    <label>Default For</label>
                    <input type="text" id="template-for" placeholder="Team/Person">
                </div>
            </div>
            
            <button onclick="addTemplate()">Add Template</button>
            
            <div class="template-list" id="template-list"></div>
        </div>
    </div>
    
    <div class="app-container">
        <!-- Header -->
        <div class="header">
            <div class="header-content">
                <div class="app-title">⚡ Productivity Hub</div>
                
                <div class="header-right">
                    <!-- Pomodoro Timer -->
                    <div class="pomodoro">
                        <div>
                            <div class="timer-display" id="timer-display">25:00</div>
                            <div class="timer-label" id="timer-label">Focus Time</div>
                        </div>
                        <div class="timer-controls">
                            <button class="timer-btn start" id="timer-start" onclick="startTimer()">Start</button>
                            <button class="timer-btn" onclick="resetTimer()">Reset</button>
                        </div>
                    </div>
                    
                    <div class="stats-bar">
                        <div class="stat-item">
                            <span class="stat-value today" id="today-count">0</span>
                            <span>Today</span>
                        </div>
                        <div class="stat-item">
                            <span class="stat-value done" id="completed-count">0</span>
                            <span>Done</span>
                        </div>
                        <div class="stat-item">
                            <span class="stat-value snippets" id="snippets-count">0</span>
                            <span>Snippets</span>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        
        <!-- Main Layout -->
        <div class="main-layout">
            <!-- Left Panel: Tasks -->
            <div class="panel">
                <!-- Task Input -->
                <div class="task-input-section">
                    <div class="section-title">➕ Add Task</div>
                    
                    <!-- Templates -->
                    <div class="templates-section">
                        <label style="display: block; font-size: 11px; color: #9ca3af; margin-bottom: 6px; text-transform: uppercase;">Quick Templates</label>
                        <div class="templates-grid" id="templates-grid"></div>
                        <button class="manage-templates-btn" onclick="openTemplatesModal()">+ Manage Templates</button>
                    </div>
                    
                    <div class="input-row">
                        <label>Task Name</label>
                        <input type="text" id="task-name" placeholder="What needs doing?" autofocus>
                    </div>
                    
                    <div class="input-grid">
                        <div class="input-row">
                            <label>Priority</label>
                            <select id="task-priority">
                                <option value="high">High</option>
                                <option value="medium" selected>Medium</option>
                                <option value="low">Low</option>
                            </select>
                        </div>
                        
                        <div class="input-row">
                            <label>Est. Time</label>
                            <select id="task-time">
                                <option value="15min">15 min</option>
                                <option value="30min">30 min</option>
                                <option value="1hr">1 hour</option>
                                <option value="2hr">2 hours</option>
                                <option value="4hr">4 hours</option>
                                <option value="1day">1 day</option>
                                <option value="2-3days">2-3 days</option>
                                <option value="1week">1 week</option>
                            </select>
                        </div>
                    </div>
                    
                    <div class="input-grid">
                        <div class="input-row">
                            <label>Do When</label>
                            <select id="task-when">
                                <option value="today" selected>Today</option>
                                <option value="tomorrow">Tomorrow</option>
                                <option value="later">Later</option>
                            </select>
                        </div>
                        
                        <div class="input-row">
                            <label>For</label>
                            <input type="text" id="task-for" placeholder="Team/Person">
                        </div>
                    </div>
                    
                    <button onclick="addTask()">Add Task</button>
                    <div class="keyboard-hint">⏎ Press Enter in task name to add</div>
                </div>
                
                <!-- Task List -->
                <div class="task-list-section">
                    <div class="task-group">
                        <div class="task-group-title">
                            🔥 TODAY
                            <span class="task-count" id="today-badge">0</span>
                        </div>
                        <div id="today-tasks"></div>
                    </div>
                    
                    <div class="task-group">
                        <div class="task-group-title">
                            📅 TOMORROW
                            <span class="task-count" id="tomorrow-badge">0</span>
                        </div>
                        <div id="tomorrow-tasks"></div>
                    </div>
                    
                    <div class="task-group">
                        <div class="task-group-title">
                            📦 LATER
                            <span class="task-count" id="later-badge">0</span>
                        </div>
                        <div id="later-tasks"></div>
                    </div>
                </div>
            </div>
            
            <!-- Center Panel: Code Snippets -->
            <div class="center-panel">
                <div class="search-bar">
                    <div class="search-input-container">
                        <input 
                            type="text" 
                            class="search-input" 
                            id="snippet-search"
                            placeholder="Search snippets..."
                            oninput="filterSnippets()"
                        >
                        <span class="search-icon">🔍</span>
                    </div>
                    
                    <div class="filter-tabs">
                        <div class="filter-tab active" onclick="filterByCategory('all')">All</div>
                        <div class="filter-tab" onclick="filterByCategory('alarm')">Alarm</div>
                        <div class="filter-tab" onclick="filterByCategory('sap')">SAP</div>
                        <div class="filter-tab" onclick="filterByCategory('site')">Site</div>
                        <div class="filter-tab" onclick="filterByCategory('cleansing')">Cleansing</div>
                    </div>
                </div>
                
                <div class="snippets-container">
                    <!-- Add Snippet Form -->
                    <div class="add-snippet-form">
                        <div class="section-title">➕ Add Code Snippet</div>
                        
                        <div class="input-row">
                            <label>Title</label>
                            <input type="text" id="snippet-title" placeholder="e.g., Get High Priority Alarms">
                        </div>
                        
                        <div class="input-row">
                            <label>Category</label>
                            <select id="snippet-category">
                                <option value="alarm">Alarm Query</option>
                                <option value="sap">SAP Query</option>
                                <option value="site">Site Query</option>
                                <option value="cleansing">Data Cleansing</option>
                            </select>
                        </div>
                        
                        <div class="input-row">
                            <label>Description</label>
                            <input type="text" id="snippet-description" placeholder="What does this do?">
                        </div>
                        
                        <div class="input-row">
                            <label>Tags (press Enter to add)</label>
                            <div class="tags-input-container">
                                <div class="tags-display" id="snippet-tags-display"></div>
                                <div class="tag-input-row">
                                    <input type="text" id="snippet-tag-input" placeholder="e.g., urgent, priority-1">
                                    <button class="small" onclick="addTag()">Add Tag</button>
                                </div>
                            </div>
                        </div>
                        
                        <div class="input-row">
                            <label>Code</label>
                            <textarea id="snippet-code" rows="4" placeholder="Paste your SQL/code here..."></textarea>
                        </div>
                        
                        <div class="form-actions">
                            <button onclick="addSnippet()">Save Snippet</button>
                            <button class="secondary" onclick="clearSnippetForm()">Clear</button>
                        </div>
                    </div>
                    
                    <!-- Snippets List -->
                    <div id="snippets-list"></div>
                </div>
            </div>
            
            <!-- Right Panel: Log & Utilities -->
            <div class="panel right">
                <!-- Quick Brain Dump -->
                <div class="utility-section">
                    <div class="section-title">🧠 Quick Capture</div>
                    <textarea 
                        class="brain-dump" 
                        id="brain-dump"
                        placeholder="Dump thoughts here... (auto-saves)"
                        oninput="saveBrainDump()"
                    ></textarea>
                    
                    <div class="quick-questions">
                        <div class="question-card">
                            <div class="question-text">Before starting:</div>
                            <div class="question-answer">What if I don't do this?</div>
                        </div>
                        <div class="question-card">
                            <div class="question-text">Already done 3x?</div>
                            <div class="question-answer">Time to automate it</div>
                        </div>
                        <div class="question-card">
                            <div class="question-text">Is this the MVP?</div>
                            <div class="question-answer">20% effort, 80% value</div>
                        </div>
                    </div>
                </div>
                
                <!-- Log Section -->
                <div class="log-section">
                    <div class="section-title">✅ Completed Tasks</div>
                    <div id="log-container"></div>
                </div>
            </div>
        </div>
    </div>
    
    <script>
        let data = {
            tasks: [],
            log: [],
            snippets: [],
            brain_dump: [],
            templates: []
        };
        
        let currentCategory = 'all';
        let currentTags = [];
        
        // Timer variables
        let timerInterval = null;
        let timeLeft = 25 * 60; // 25 minutes in seconds
        let isWorkSession = true;
        let timerRunning = false;
        
        // Load data on start
        function loadData() {
            fetch('/api/data')
                .then(r => r.json())
                .then(d => {
                    data = d;
                    renderTasks();
                    renderSnippets();
                    renderLog();
                    renderTemplates();
                    updateStats();
                    loadBrainDump();
                });
        }
        
        function saveData() {
            fetch('/api/data', {
                method: 'POST',
                headers: {'Content-Type': 'application/json'},
                body: JSON.stringify(data)
            });
        }
        
        // Templates
        function openTemplatesModal() {
            document.getElementById('templates-modal').classList.add('show');
            renderTemplateList();
        }
        
        function closeTemplatesModal() {
            document.getElementById('templates-modal').classList.remove('show');
        }
        
        function addTemplate() {
            const name = document.getElementById('template-name').value.trim();
            if (!name) return;
            
            const template = {
                id: Date.now(),
                name: name,
                priority: document.getElementById('template-priority').value,
                time: document.getElementById('template-time').value,
                when: document.getElementById('template-when').value,
                for: document.getElementById('template-for').value
            };
            
            data.templates.push(template);
            
            // Clear form
            document.getElementById('template-name').value = '';
            document.getElementById('template-for').value = '';
            
            saveData();
            renderTemplates();
            renderTemplateList();
        }
        
        function deleteTemplate(id) {
            if (confirm('Delete this template?')) {
                data.templates = data.templates.filter(t => t.id !== id);
                saveData();
                renderTemplates();
                renderTemplateList();
            }
        }
        
        function useTemplate(template) {
            document.getElementById('task-name').value = template.name;
            document.getElementById('task-priority').value = template.priority;
            document.getElementById('task-time').value = template.time;
            document.getElementById('task-when').value = template.when;
            document.getElementById('task-for').value = template.for;
            document.getElementById('task-name').focus();
        }
        
        function renderTemplates() {
            const container = document.getElementById('templates-grid');
            const templates = data.templates.slice(0, 6); // Show max 6
            
            if (templates.length === 0) {
                container.innerHTML = '<div style="grid-column: 1 / -1; text-align: center; color: #6b7280; font-size: 11px; padding: 10px;">No templates yet</div>';
                return;
            }
            
            container.innerHTML = templates.map(t => `
                <div class="template-btn" onclick='useTemplate(${JSON.stringify(t).replace(/'/g, "&#39;")})'>
                    ${escapeHtml(t.name)}
                </div>
            `).join('');
        }
        
        function renderTemplateList() {
            const container = document.getElementById('template-list');
            
            if (data.templates.length === 0) {
                container.innerHTML = '<div class="empty-state">No templates yet</div>';
                return;
            }
            
            container.innerHTML = data.templates.map(t => `
                <div class="template-item">
                    <div class="template-info">
                        <div class="template-name">${escapeHtml(t.name)}</div>
                        <div class="template-details">${t.priority} • ${t.time} • ${t.when}${t.for ? ' • ' + escapeHtml(t.for) : ''}</div>
                    </div>
                    <button class="small delete" onclick="deleteTemplate(${t.id})">Delete</button>
                </div>
            `).join('');
        }
        
        // Tasks
        function addTask() {
            const name = document.getElementById('task-name').value.trim();
            if (!name) return;
            
            const task = {
                id: Date.now(),
                name: name,
                priority: document.getElementById('task-priority').value,
                time: document.getElementById('task-time').value,
                when: document.getElementById('task-when').value,
                for: document.getElementById('task-for').value,
                created: new Date().toISOString()
            };
            
            data.tasks.push(task);
            
            // Clear form
            document.getElementById('task-name').value = '';
            document.getElementById('task-for').value = '';
            document.getElementById('task-priority').value = 'medium';
            document.getElementById('task-when').value = 'today';
            
            saveData();
            renderTasks();
            updateStats();
            
            document.getElementById('task-name').focus();
        }
        
        function completeTask(id) {
            const task = data.tasks.find(t => t.id === id);
            if (task) {
                data.log.unshift({
                    ...task,
                    completed: new Date().toISOString()
                });
                data.tasks = data.tasks.filter(t => t.id !== id);
                saveData();
                renderTasks();
                renderLog();
                updateStats();
            }
        }
        
        function deleteTask(id) {
            data.tasks = data.tasks.filter(t => t.id !== id);
            saveData();
            renderTasks();
            updateStats();
        }
        
        function renderTasks() {
            const today = data.tasks.filter(t => t.when === 'today');
            const tomorrow = data.tasks.filter(t => t.when === 'tomorrow');
            const later = data.tasks.filter(t => t.when === 'later');
            
            document.getElementById('today-badge').textContent = today.length;
            document.getElementById('tomorrow-badge').textContent = tomorrow.length;
            document.getElementById('later-badge').textContent = later.length;
            
            renderTaskGroup('today-tasks', today);
            renderTaskGroup('tomorrow-tasks', tomorrow);
            renderTaskGroup('later-tasks', later);
        }
        
        function renderTaskGroup(elementId, tasks) {
            const container = document.getElementById(elementId);
            
            if (tasks.length === 0) {
                container.innerHTML = '<div class="empty-state">No tasks here 🎉</div>';
                return;
            }
            
            container.innerHTML = tasks.map(task => `
                <div class="task-item">
                    <div class="task-header">
                        <div class="task-title">${escapeHtml(task.name)}</div>
                    </div>
                    <div class="task-badges">
                        <span class="badge priority-${task.priority}">${task.priority}</span>
                        <span class="badge time">⏱ ${task.time}</span>
                        ${task.for ? `<span class="badge stakeholder">👤 ${escapeHtml(task.for)}</span>` : ''}
                    </div>
                    <div class="task-actions">
                        <button class="small complete" onclick="completeTask(${task.id})">✓ Complete</button>
                        <button class="small delete" onclick="deleteTask(${task.id})">✕ Delete</button>
                    </div>
                </div>
            `).join('');
        }
        
        // Tags
        function addTag() {
            const input = document.getElementById('snippet-tag-input');
            const tag = input.value.trim().toLowerCase();
            
            if (tag && !currentTags.includes(tag)) {
                currentTags.push(tag);
                input.value = '';
                renderCurrentTags();
            }
        }
        
        function removeTag(tag) {
            currentTags = currentTags.filter(t => t !== tag);
            renderCurrentTags();
        }
        
        function renderCurrentTags() {
            const container = document.getElementById('snippet-tags-display');
            
            if (currentTags.length === 0) {
                container.innerHTML = '';
                return;
            }
            
            container.innerHTML = currentTags.map(tag => `
                <div class="tag-item">
                    ${escapeHtml(tag)}
                    <span class="tag-remove" onclick="removeTag('${tag}')">×</span>
                </div>
            `).join('');
        }
        
        // Snippets
        function addSnippet() {
            const title = document.getElementById('snippet-title').value.trim();
            const code = document.getElementById('snippet-code').value.trim();
            
            if (!title || !code) {
                alert('Please fill in title and code');
                return;
            }
            
            const snippet = {
                id: Date.now(),
                title: title,
                category: document.getElementById('snippet-category').value,
                description: document.getElementById('snippet-description').value,
                tags: [...currentTags],
                code: code,
                created: new Date().toISOString()
            };
            
            data.snippets.push(snippet);
            clearSnippetForm();
            saveData();
            renderSnippets();
            updateStats();
        }
        
        function clearSnippetForm() {
            document.getElementById('snippet-title').value = '';
            document.getElementById('snippet-description').value = '';
            document.getElementById('snippet-code').value = '';
            currentTags = [];
            renderCurrentTags();
        }
        
        function deleteSnippet(id) {
            if (confirm('Delete this snippet?')) {
                data.snippets = data.snippets.filter(s => s.id !== id);
                saveData();
                renderSnippets();
                updateStats();
            }
        }
        
        function copySnippet(code) {
            navigator.clipboard.writeText(code).then(() => {
                const notification = document.getElementById('copied-notification');
                notification.classList.add('show');
                setTimeout(() => {
                    notification.classList.remove('show');
                }, 2000);
            });
        }
        
        function filterByCategory(category) {
            currentCategory = category;
            
            // Update active tab
            document.querySelectorAll('.filter-tab').forEach(tab => {
                tab.classList.remove('active');
            });
            event.target.classList.add('active');
            
            renderSnippets();
        }
        
        function filterSnippets() {
            renderSnippets();
        }
        
        function renderSnippets() {
            const searchTerm = document.getElementById('snippet-search').value.toLowerCase();
            
            let filtered = data.snippets;
            
            // Filter by category
            if (currentCategory !== 'all') {
                filtered = filtered.filter(s => s.category === currentCategory);
            }
            
            // Filter by search (including tags)
            if (searchTerm) {
                filtered = filtered.filter(s => 
                    s.title.toLowerCase().includes(searchTerm) ||
                    s.description.toLowerCase().includes(searchTerm) ||
                    s.code.toLowerCase().includes(searchTerm) ||
                    (s.tags && s.tags.some(tag => tag.includes(searchTerm)))
                );
            }
            
            const container = document.getElementById('snippets-list');
            
            if (filtered.length === 0) {
                container.innerHTML = '<div class="empty-state">No snippets found. Add one above!</div>';
                return;
            }
            
            container.innerHTML = filtered.map(snippet => `
                <div class="snippet-card">
                    <div class="snippet-header">
                        <div class="snippet-title">${escapeHtml(snippet.title)}</div>
                        <div class="snippet-category">${snippet.category}</div>
                    </div>
                    ${snippet.description ? `<div class="snippet-description">${escapeHtml(snippet.description)}</div>` : ''}
                    ${snippet.tags && snippet.tags.length > 0 ? `
                        <div class="snippet-tags">
                            ${snippet.tags.map(tag => `<span class="tag">${escapeHtml(tag)}</span>`).join('')}
                        </div>
                    ` : ''}
                    <div class="snippet-code">${escapeHtml(snippet.code)}</div>
                    <div class="snippet-actions">
                        <button class="small" onclick='copySnippet(\`${snippet.code.replace(/`/g, '\\`').replace(/\$/g, '\\$')}\`)'>📋 Copy</button>
                        <button class="small delete" onclick="deleteSnippet(${snippet.id})">✕ Delete</button>
                    </div>
                </div>
            `).join('');
        }
        
        // Log
        function renderLog() {
            const container = document.getElementById('log-container');
            
            if (data.log.length === 0) {
                container.innerHTML = '<div class="empty-state">No completed tasks yet</div>';
                return;
            }
            
            // Group by date
            const grouped = {};
            data.log.forEach(entry => {
                const date = new Date(entry.completed).toDateString();
                if (!grouped[date]) grouped[date] = [];
                grouped[date].push(entry);
            });
            
            container.innerHTML = Object.keys(grouped).slice(0, 7).map(date => `
                <div class="log-date-group">
                    <div class="log-date-header">${formatLogDate(date)}</div>
                    ${grouped[date].map(entry => `
                        <div class="log-entry">
                            <div class="log-task-name">${escapeHtml(entry.name)}</div>
                            <div class="log-meta">
                                <span>${entry.time} • ${entry.priority}</span>
                                <span>${formatRelativeTime(entry.completed)}</span>
                            </div>
                        </div>
                    `).join('')}
                </div>
            `).join('');
        }
        
        // Brain Dump
        function saveBrainDump() {
            const text = document.getElementById('brain-dump').value;
            data.brain_dump = [{text: text, updated: new Date().toISOString()}];
            saveData();
        }
        
        function loadBrainDump() {
            if (data.brain_dump && data.brain_dump.length > 0) {
                document.getElementById('brain-dump').value = data.brain_dump[0].text || '';
            }
        }
        
        // Pomodoro Timer
        function startTimer() {
            if (timerRunning) {
                pauseTimer();
                return;
            }
            timerComplete();
            timerRunning = true;
            document.getElementById('timer-start').textContent = 'Pause';
            document.getElementById('timer-start').classList.remove('start');
            document.getElementById('timer-start').classList.add('stop');
            
            timerInterval = setInterval(() => {
                timeLeft--;
                updateTimerDisplay();
                
                if (timeLeft <= 0) {
                    timerComplete();
                }
            }, 1000);
        }
        
        function pauseTimer() {
            timerRunning = false;
            clearInterval(timerInterval);
            document.getElementById('timer-start').textContent = 'Start';
            document.getElementById('timer-start').classList.add('start');
            document.getElementById('timer-start').classList.remove('stop');
        }
        
        function resetTimer() {
            pauseTimer();
            isWorkSession = true;
            timeLeft = 25 * 60;
            updateTimerDisplay();
            document.getElementById('timer-label').textContent = 'Focus Time';
            document.getElementById('timer-display').classList.remove('break');
            document.getElementById('timer-display').classList.remove('active');
        }
        
        function timerComplete() {
            pauseTimer();
            
            // Play sound or notification
            alert(isWorkSession ? '🎉 Focus session complete! Take a break.' : '✅ Break over! Ready to focus?');
            
            // Switch session type
            isWorkSession = !isWorkSession;
            timeLeft = isWorkSession ? 25 * 60 : 5 * 60;
            
            document.getElementById('timer-label').textContent = isWorkSession ? 'Focus Time' : 'Break Time';
            
            if (isWorkSession) {
                document.getElementById('timer-display').classList.remove('break');
            } else {
                document.getElementById('timer-display').classList.add('break');
            }
            
            updateTimerDisplay();
        }
        
        function updateTimerDisplay() {
            const minutes = Math.floor(timeLeft / 60);
            const seconds = timeLeft % 60;
            const display = `${minutes.toString().padStart(2, '0')}:${seconds.toString().padStart(2, '0')}`;
            
            document.getElementById('timer-display').textContent = display;
            
            if (timerRunning) {
                document.getElementById('timer-display').classList.add('active');
            } else {
                document.getElementById('timer-display').classList.remove('active');
            }
            
            // Update page title
            if (timerRunning) {
                document.title = `${display} - Productivity Hub`;
            } else {
                document.title = 'Productivity Hub';
            }
        }
        
        // Stats
        function updateStats() {
            const todayTasks = data.tasks.filter(t => t.when === 'today').length;
            document.getElementById('today-count').textContent = todayTasks;
            document.getElementById('completed-count').textContent = data.log.length;
            document.getElementById('snippets-count').textContent = data.snippets.length;
        }
        
        // Utilities
        function escapeHtml(text) {
            const div = document.createElement('div');
            div.textContent = text;
            return div.innerHTML;
        }
        
        function formatRelativeTime(isoString) {
            const date = new Date(isoString);
            const now = new Date();
            const diff = now - date;
            const minutes = Math.floor(diff / 60000);
            const hours = Math.floor(minutes / 60);
            const days = Math.floor(hours / 24);
            
            if (minutes < 1) return 'just now';
            if (minutes < 60) return `${minutes}m ago`;
            if (hours < 24) return `${hours}h ago`;
            if (days === 0) return 'today';
            if (days === 1) return 'yesterday';
            return `${days}d ago`;
        }
        
        function formatLogDate(dateString) {
            const date = new Date(dateString);
            const today = new Date();
            const yesterday = new Date(today);
            yesterday.setDate(yesterday.getDate() - 1);
            
            if (date.toDateString() === today.toDateString()) {
                return 'Today';
            } else if (date.toDateString() === yesterday.toDateString()) {
                return 'Yesterday';
            } else {
                return date.toLocaleDateString('en-US', { weekday: 'long', month: 'short', day: 'numeric' });
            }
        }
        
        // Keyboard shortcuts
        document.getElementById('task-name').addEventListener('keypress', (e) => {
            if (e.key === 'Enter') addTask();
        });
        
        document.getElementById('snippet-tag-input').addEventListener('keypress', (e) => {
            if (e.key === 'Enter') {
                e.preventDefault();
                addTag();
            }
        });
        
        // Initialize
        loadData();
    </script>
</body>
</html>
'''

@app.route('/')
def index():
    return render_template_string(HTML)

@app.route('/api/data', methods=['GET', 'POST'])
def handle_data():
    if request.method == 'GET':
        return jsonify(load_data())
    else:
        data = request.json
        save_data(data)
        return jsonify({"status": "ok"})

if __name__ == '__main__':
    print("🚀 Starting Productivity Hub...")
    print("📝 Open http://localhost:5000")
    print("💾 Data saved to productivity_data.json")
    print("\n✨ New Features:")
    print("  • ⏱️  Pomodoro timer (25min focus / 5min break)")
    print("  • 📋 Task templates for common workflows")
    print("  • 🏷️  Snippet tags for better organization")
    print("  • 🔍 Search snippets by tags")
    app.run(debug=True, port=5000)
